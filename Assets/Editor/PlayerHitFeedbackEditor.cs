using CardGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[CustomEditor(typeof(PlayerHitFeedback))]
public sealed class PlayerHitFeedbackEditor : Editor
{
    private PlayerHitFeedback _hit;
    private double _start;
    private bool _previewing;
    private bool _hold;

    private void OnEnable()
    {
        _hit = (PlayerHitFeedback)target;
        EditorSceneManager.sceneSaving += BeforeSave;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private void OnDisable()
    {
        StopPreview();
        EditorSceneManager.sceneSaving -= BeforeSave;
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
    }

    private void BeforeSave(Scene scene, string path)
    {
        if (_hit && _hit.gameObject.scene == scene) StopPreview();
    }

    private void OnPlayModeChanged(PlayModeStateChange state) => StopPreview();

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        Field("battle", "전투 화면");
        Field("shakeDistance", "흔들림 강도");
        Field("shakeDuration", "흔들림 시간 (초)");
        Field("m_Color", "가장자리 색상과 불투명도");
        Field("edgeWidth", "가장자리 폭");
        Field("flashDuration", "붉은 효과 시간 (초)");
        if (serializedObject.ApplyModifiedProperties() && _hold) _hit.Sample(0f);

        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("피격 재생")) Preview(false);
            if (GUILayout.Button("피격 순간 보기")) Preview(true);
            if (GUILayout.Button("원래대로")) StopPreview();
        }
    }

    private void Field(string name, string label) =>
        EditorGUILayout.PropertyField(serializedObject.FindProperty(name), new GUIContent(label));

    private void Preview(bool hold)
    {
        StopPreview();
        _previewing = true;
        _hold = hold;
        _start = EditorApplication.timeSinceStartup;
        _hit.Sample(0f);
        if (!hold) EditorApplication.update += Tick;
        SceneView.RepaintAll();
    }

    private void Tick()
    {
        float elapsed = (float)(EditorApplication.timeSinceStartup - _start);
        if (!_hit || elapsed >= _hit.Duration)
        {
            StopPreview();
            return;
        }
        _hit.Sample(elapsed);
        SceneView.RepaintAll();
        EditorApplication.QueuePlayerLoopUpdate();
    }

    private void StopPreview()
    {
        if (!_previewing) return;
        EditorApplication.update -= Tick;
        _previewing = _hold = false;
        if (_hit) _hit.Stop();
        SceneView.RepaintAll();
    }
}
