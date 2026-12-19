using UnityEditor;
using UnityEngine;
using CardGame.UI;

[CustomEditor(typeof(DungeonUI))]
public class DungeonUIEditor : Editor
{
    int previewTerm;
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
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("전투 UI 편집", EditorStyles.boldLabel);
            var hit = ui.GetComponentInChildren<PlayerHitFeedback>(true);
            if (hit && GUILayout.Button("플레이어 피격 연출 편집 및 미리보기"))
                Selection.activeGameObject = hit.gameObject;
            var drawing = ui.GetComponentInChildren<CardGame.Drawing.DrawChallengePopup>(true);
            if (drawing && GUILayout.Button("그리기 성공 · 실패 연출 편집 및 미리보기"))
                Selection.activeGameObject = drawing.gameObject;
            using (new EditorGUILayout.HorizontalScope())
            {
                var meters = ui.transform.Find("Battle/Dungeon skin/Player bars");
                if (meters && GUILayout.Button("플레이어 상태 바"))
                    Selection.activeGameObject = meters.gameObject;
                var hand = ui.GetComponentInChildren<HandView>(true);
                if (hand && GUILayout.Button("손패 배치"))
                    Selection.activeGameObject = hand.gameObject;
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("몬스터 체력바")) SelectEnemyParts("track");
                if (GUILayout.Button("몬스터 체력 숫자")) SelectEnemyParts("caption");
            }
            EditorGUILayout.LabelField("방어도 미리보기", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("방어 있음")) PreviewBlock(ui, true);
                if (GUILayout.Button("방어 없음")) PreviewBlock(ui, false);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("방패 아이콘")) SelectBlockParts(ui, view => view.Shield);
                if (GUILayout.Button("방어 숫자")) SelectBlockParts(ui, view => view.Amount);
                if (GUILayout.Button("회색 테두리")) SelectBlockParts(ui, view => view.Border);
            }
            var help = ui.GetComponent<CardEffectPopup>();
            if (help && help.Terms != null && help.Terms.Length > 0)
            {
                EditorGUILayout.LabelField("카드 효과 미리보기", EditorStyles.boldLabel);
                using (new EditorGUILayout.HorizontalScope())
                {
                    var keys = System.Array.ConvertAll(help.Terms, term => term.keyword);
                    previewTerm = EditorGUILayout.Popup(Mathf.Clamp(previewTerm, 0, keys.Length - 1), keys);
                    if (GUILayout.Button("설명 보기"))
                    {
                        var hand = (RectTransform)ui.transform.Find("Battle/HandContainer");
                        Undo.RegisterFullObjectHierarchyUndo(help.Overlay, "카드 효과 설명");
                        help.Show(help.Terms[previewTerm], hand);
                        SceneView.RepaintAll();
                    }
                    if (GUILayout.Button("닫기"))
                    {
                        Undo.RecordObject(help.Overlay, "설명 닫기");
                        help.Hide();
                        SceneView.RepaintAll();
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
        EditorGUILayout.HelpBox("몬스터 체력바와 숫자는 세 자리를 함께 선택합니다. 카드 디자인은 CardUI 프리팹에서 수정하세요. 플레이하면 미리보기 값이 실제 전투 값으로 바뀝니다.", MessageType.Info);
        DrawDefaultInspector();
    }

    static void PreviewBlock(DungeonUI ui, bool visible)
    {
        foreach (var view in ui.GetComponentsInChildren<BlockView>(true))
        {
            if (!view.Border || !view.Shield) continue;
            Undo.RecordObjects(new Object[] { view.Border, view.Shield.gameObject }, "방어도 미리보기");
            view.SetVisible(visible);
        }
        SceneView.RepaintAll();
    }

    static void SelectBlockParts(DungeonUI ui, System.Func<BlockView, Component> part)
    {
        var objects = new System.Collections.Generic.List<Object>();
        foreach (var view in ui.GetComponentsInChildren<BlockView>(true))
        {
            var component = part(view);
            if (component) objects.Add(component.gameObject);
        }
        if (objects.Count > 0) Selection.objects = objects.ToArray();
    }

    void SelectEnemyParts(string field)
    {
        var bars = serializedObject.FindProperty("enemyBars");
        var objects = new System.Collections.Generic.List<Object>();
        for (int i = 0; i < bars.arraySize; i++)
        {
            var part = bars.GetArrayElementAtIndex(i).FindPropertyRelative(field).objectReferenceValue as Component;
            if (part) objects.Add(part.gameObject);
        }
        if (objects.Count > 0) Selection.objects = objects.ToArray();
    }

    static void Show(DungeonUI ui, SerializedProperty panels, int index)
    {
        var help = ui.GetComponent<CardEffectPopup>();
        if (help && help.Overlay.activeSelf)
        {
            Undo.RecordObject(help.Overlay, "설명 닫기");
            help.Hide();
        }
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
