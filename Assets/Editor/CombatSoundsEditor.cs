using CardGame.Combat;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CombatSounds))]
public sealed class CombatSoundsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.HelpBox("듣기 버튼으로 편집 모드에서도 확인할 수 있습니다. 전체 음량은 같은 오브젝트의 Audio Source → Volume에서 조절하세요.", MessageType.Info);
        EditorGUILayout.LabelField("플레이어 공격", EditorStyles.boldLabel);
        DrawCue("cutA", "칼날 A");
        DrawCue("cutB", "칼날 B");
        DrawCue("jab", "재빠른 주먹");
        DrawCue("heavyCut", "강타");
        DrawCue("cleave", "전체 공격");
        EditorGUILayout.PropertyField(serializedObject.FindProperty("hitSpacing"), new GUIContent("연속 타격 간격 (초)"));
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("피격과 방어", EditorStyles.boldLabel);
        DrawCue("hurtA", "피격 A");
        DrawCue("hurtB", "피격 B");
        DrawCue("crush", "충전 공격");
        DrawCue("deflect", "방어 / 무효화");
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("추가 피해", EditorStyles.boldLabel);
        DrawCue("thorns", "가시 반사");
        DrawCue("venom", "중독");
        DrawCue("burst", "시체 폭발");
        serializedObject.ApplyModifiedProperties();
    }

    private void DrawCue(string field, string title)
    {
        var cue = serializedObject.FindProperty(field);
        var clip = cue.FindPropertyRelative(nameof(CombatSounds.Cue.clip));
        var volume = cue.FindPropertyRelative(nameof(CombatSounds.Cue.volume));
        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.LabelField(title, GUILayout.Width(86));
            EditorGUILayout.PropertyField(clip, GUIContent.none);
            using (new EditorGUI.DisabledScope(!clip.objectReferenceValue))
            {
                if (GUILayout.Button("듣기", GUILayout.Width(44)))
                    ((CombatSounds)target).Play((CombatSounds.Cue)cue.boxedValue);
            }
        }
        EditorGUILayout.PropertyField(volume, new GUIContent("음량"));
    }
}
