using CardGame.Drawing;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PencilStrokeSound))]
public sealed class PencilStrokeSoundEditor : Editor
{
    private GameObject _preview;
    private PencilStrokeSound.Voice _voice;
    private double _start;
    private double _last;
    private bool _longStroke;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        Field("input", "그리기 입력");
        Field("paper", "연필 마찰음");
        Field("volume", "최대 음량");
        Field("speedScale", "기준 속도");
        Field("pitchRange", "음높이 변화 폭");
        Field("release", "소리 감쇠 시간 (초)");
        serializedObject.ApplyModifiedProperties();

        EditorGUILayout.HelpBox("선을 빠르게 그을수록 소리가 선명해집니다. 기준 속도를 높이면 같은 움직임에서도 더 조용하게 들립니다.", MessageType.Info);
        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode ||
                                           !serializedObject.FindProperty("paper").objectReferenceValue))
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("긴 선 듣기")) Preview(true);
            if (GUILayout.Button("짧은 획 듣기")) Preview(false);
            if (GUILayout.Button("정지")) StopPreview();
        }
    }

    private void Field(string name, string label) =>
        EditorGUILayout.PropertyField(serializedObject.FindProperty(name), new GUIContent(label));

    private void Preview(bool longStroke)
    {
        StopPreview();
        _preview = EditorUtility.CreateGameObjectWithHideFlags("Pencil preview",
            HideFlags.HideAndDontSave, typeof(AudioSource));
        _voice = new PencilStrokeSound.Voice((PencilStrokeSound)target, _preview.GetComponent<AudioSource>());
        _longStroke = longStroke;
        _start = _last = EditorApplication.timeSinceStartup;
        EditorApplication.update += Tick;
    }

    private void Tick()
    {
        double now = EditorApplication.timeSinceStartup;
        float t = (float)(now - _start);
        float duration = _longStroke ? 7f : 2.4f;
        if (!_preview || EditorApplication.isPlayingOrWillChangePlaymode || t > duration + 0.2f)
        {
            StopPreview();
            return;
        }

        float phase = Mathf.Repeat(t, 0.4f) / 0.28f;
        bool down = t < duration && (_longStroke || phase < 1f);
        float speed = _longStroke
            ? 255f + 156f * Mathf.Sin(t * 3.5f) + 60f * Mathf.Sin(t * 8f)
            : 490f * Mathf.Sin(phase * Mathf.PI);
        _voice.Step(speed, down, (float)(now - _last));
        _last = now;
    }

    private void OnDisable() => StopPreview();

    private void StopPreview()
    {
        EditorApplication.update -= Tick;
        _voice?.Stop();
        _voice = null;
        if (_preview) DestroyImmediate(_preview);
    }
}
