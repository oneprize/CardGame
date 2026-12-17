using UnityEditor;
using UnityEngine;
using CardGame.UI;

[CustomEditor(typeof(DungeonUI))]
public class DungeonUIEditor : Editor
{
    static readonly string[] Labels = { "시작 안내", "카드 보상", "도형 그리기", "덱 목록", "상점", "모닥불", "패배", "승리", "메뉴" };

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        var panels = serializedObject.FindProperty("panels");
        var ui = (DungeonUI)target;
        EditorGUILayout.LabelField("UI 미리보기", EditorStyles.boldLabel);
        using (new EditorGUI.DisabledScope(Application.isPlaying))
        {
            if (GUILayout.Button("전투 화면")) Show(ui, panels, -1);
            for (int i = 0; i < panels.arraySize; i += 3)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    for (int j = i; j < Mathf.Min(i + 3, panels.arraySize); j++)
                    {
                        var panel = panels.GetArrayElementAtIndex(j).objectReferenceValue;
                        if (!panel) continue;
                        if (GUILayout.Button(j < Labels.Length ? Labels[j] : panel.name))
                            Show(ui, panels, j);
                    }
                }
            }
            if (GUILayout.Button("카드 프리팹 폴더 열기"))
            {
                var folder = AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/Resources/CardUI");
                Selection.activeObject = folder;
                EditorGUIUtility.PingObject(folder);
            }
        }
        EditorGUILayout.HelpBox("카드 디자인은 CardUI 프리팹에서 수정하세요. 미리보기용 카드와 열린 창은 플레이 시작 시 숨겨집니다.", MessageType.Info);
        DrawDefaultInspector();
    }

    static void Show(DungeonUI ui, SerializedProperty panels, int index)
    {
        for (int i = 0; i < panels.arraySize; i++)
        {
            var panel = panels.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
            if (!panel || panel.activeSelf == (i == index)) continue;
            Undo.RecordObject(panel, "UI 미리보기");
            panel.SetActive(i == index);
            if (i == index) EditorGUIUtility.PingObject(panel);
        }
        SceneView.RepaintAll();
    }
}
