using CardGame.Drawing;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[CustomEditor(typeof(DrawChallengePopup))]
public sealed class DrawChallengePopupEditor : Editor
{
    private DrawChallengePopup _popup;
    private bool _previewing;
    private bool _wasVisible;
    private double _start;
    private float _progress;
    private bool _success = true;

    private void OnEnable()
    {
        _popup = (DrawChallengePopup)target;
        EditorSceneManager.sceneSaving += BeforeSave;
        EditorApplication.playModeStateChanged += PlayModeChanged;
    }

    private void OnDisable()
    {
        StopPreview();
        EditorSceneManager.sceneSaving -= BeforeSave;
        EditorApplication.playModeStateChanged -= PlayModeChanged;
    }

    private void BeforeSave(Scene scene, string path)
    {
        if (_popup && _popup.gameObject.scene == scene) StopPreview();
    }

    private void PlayModeChanged(PlayModeStateChange state) => StopPreview();

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.LabelField("그리기 판정 연출", EditorStyles.boldLabel);
        Field("duration", "전체 시간 (초)");
        Field("rise", "성공 시 상승 높이");
        Field("shake", "실패 시 흔들림 폭");
        Field("fallAngle", "실패 시 낙하 각도");
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("판정 효과음", EditorStyles.boldLabel);
        Field("successSound", "성공 효과음");
        Field("successVolume", "성공 음량");
        Field("failureSound", "실패 효과음");
        Field("failureVolume", "실패 음량");
        if (serializedObject.ApplyModifiedProperties() && _previewing) Sample(_progress);

        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode ||
                                           EditorUtility.IsPersistent(_popup) || !HasReferences()))
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("성공 재생")) Preview(true);
                if (GUILayout.Button("실패 재생")) Preview(false);
                if (GUILayout.Button("원래대로")) StopPreview();
            }
            EditorGUI.BeginChangeCheck();
            float position = EditorGUILayout.Slider(_success ? "성공 미리보기" : "실패 미리보기",
                                                     _progress, 0f, 1f);
            if (EditorGUI.EndChangeCheck())
            {
                if (!_previewing) Preview(_success, false);
                else _popup.StopResultSound();
                EditorApplication.update -= Tick;
                Sample(position);
            }
        }

        using (new EditorGUI.DisabledScope(_previewing))
        {
            EditorGUILayout.Space();
            Field("window", "그리기 창");
            Field("dimmer", "배경 어둡기");
            Field("instructionText", "안내 문구");
            Field("timerText", "남은 시간");
            serializedObject.ApplyModifiedProperties();
        }
    }

    private bool HasReferences() =>
        serializedObject.FindProperty("window").objectReferenceValue &&
        serializedObject.FindProperty("dimmer").objectReferenceValue &&
        serializedObject.FindProperty("instructionText").objectReferenceValue &&
        serializedObject.FindProperty("timerText").objectReferenceValue;

    private void Field(string field, string label) =>
        EditorGUILayout.PropertyField(serializedObject.FindProperty(field), new GUIContent(label));

    private void Preview(bool success, bool playSound = true)
    {
        StopPreview();
        _wasVisible = _popup.gameObject.activeSelf;
        _popup.gameObject.SetActive(true);
        _success = success;
        _popup.ShowResult(success, 96.5f, playSound);
        _previewing = true;
        _start = EditorApplication.timeSinceStartup;
        Sample(0f);
        EditorApplication.update += Tick;
    }

    private void Tick()
    {
        if (!_popup || !_popup.isActiveAndEnabled)
        {
            StopPreview();
            return;
        }
        float t = (float)(EditorApplication.timeSinceStartup - _start) / _popup.Duration;
        if (t >= 1f) StopPreview();
        else Sample(t);
    }

    private void Sample(float progress)
    {
        _progress = progress;
        _popup.SampleResult(progress);
        Repaint();
        SceneView.RepaintAll();
        EditorApplication.QueuePlayerLoopUpdate();
    }

    private void StopPreview()
    {
        if (!_previewing) return;
        EditorApplication.update -= Tick;
        _previewing = false;
        _progress = 0f;
        if (_popup)
        {
            _popup.ResetResult();
            _popup.gameObject.SetActive(_wasVisible);
        }
        Repaint();
        SceneView.RepaintAll();
    }
}
