using UnityEngine;
using UnityEngine.UI;

namespace CardGame.Drawing
{
    // Only the window moves. The full-screen dimmer keeps blocking clicks until the result ends.
    [RequireComponent(typeof(AudioSource))]
    public sealed class DrawChallengePopup : MonoBehaviour
    {
        [SerializeField] private RectTransform window;
        [SerializeField] private Image dimmer;
        [SerializeField] private Text instructionText;
        [SerializeField] private Text timerText;

        private const float AuthoredDuration = 0.6f;
        [SerializeField, Range(0.3f, 1.5f)] private float duration = AuthoredDuration;
        [SerializeField, Range(0f, 40f)] private float rise = 18f;
        [SerializeField, Range(0f, 24f)] private float shake = 9f;
        [SerializeField, Range(-10f, 10f)] private float fallAngle = -4f;

        [SerializeField] private AudioClip successSound;
        [SerializeField, Range(0f, 1f)] private float successVolume = 0.42f;
        [SerializeField] private AudioClip failureSound;
        [SerializeField, Range(0f, 1f)] private float failureVolume = 0.54f;

        private AudioSource _playingSource;
        private float _originalPitch;
        private bool _showingResult;
        private bool _success;
        private Vector3 _position;
        private Quaternion _rotation;
        private float _dimAlpha;
        private string _instruction;
        private Color _color;
        private string _timer;

        public float Duration => duration;

        public void Show(string cardLabel, float timeLimit)
        {
            ResetResult();
            gameObject.SetActive(true);
            instructionText.text = string.IsNullOrEmpty(cardLabel)
                ? "가이드를 따라 그리세요" : $"{cardLabel} - 가이드를 따라 그리세요";
            instructionText.color = new Color(1f, 0.96f, 0.87f);
            SetTime(timeLimit);
        }

        public void SetTime(float remaining) => timerText.text = $"{remaining:0.0}s";

        public void ShowResult(bool success, float score, bool playSound = true)
        {
            ResetResult();
            _success = success;
            _position = window.localPosition;
            _rotation = window.localRotation;
            _dimAlpha = dimmer.canvasRenderer.GetAlpha();
            _instruction = instructionText.text;
            _color = instructionText.color;
            _timer = timerText.text;
            _showingResult = true;

            instructionText.text = success ? $"성공! (싱크율 {score:0.0}%)" : "실패...";
            instructionText.color = success ? new Color(0.48f, 1f, 0.68f) : new Color(1f, 0.54f, 0.49f);
            timerText.text = string.Empty;

            if (playSound) PlayResultSound(success ? successSound : failureSound,
                                           success ? successVolume : failureVolume);
        }

        private void PlayResultSound(AudioClip clip, float volume)
        {
            if (!clip || volume <= 0f || !TryGetComponent(out AudioSource source) ||
                !source.isActiveAndEnabled) return;

            // Both clips change from the initial gesture to the fall at 42% of the animation.
            _playingSource = source;
            _originalPitch = source.pitch;
            source.pitch = _originalPitch * AuthoredDuration / duration;
            source.PlayOneShot(clip, volume);
        }

        public void StopResultSound()
        {
            if (!_playingSource) return;
            _playingSource.Stop();
            _playingSource.pitch = _originalPitch;
            _playingSource = null;
        }

        // Absolute poses allow scrubbing in either direction without accumulating offsets.
        public void SampleResult(float progress)
        {
            if (!_showingResult) return;
            float beat = Mathf.Clamp01(progress / 0.42f);
            float descent = Mathf.InverseLerp(0.42f, 1f, progress);
            float x = 0f, lift = 0f, tilt = 0f;
            float drop = descent * descent;
            if (_success)
            {
                lift = rise * (1f - Mathf.Pow(1f - beat, 3f));
                drop = Mathf.SmoothStep(0f, 1f, descent);
            }
            else
            {
                float wave = Mathf.Sin(beat * Mathf.PI * 5f) * (1f - beat * beat);
                x = shake * wave;
                tilt = -0.14f * x + fallAngle * descent;
            }

            // Account for the actual Canvas height, authored offset and the tilted upper corner.
            var parent = (RectTransform)window.parent;
            window.localRotation = _rotation * Quaternion.Euler(0f, 0f, tilt);
            var rect = window.rect;
            float top = _position.y + rect.yMax * window.localScale.y;
            float margin = Mathf.Abs(Mathf.Sin(tilt * Mathf.Deg2Rad)) * rect.width * window.localScale.x + 8f;
            float y = Mathf.Lerp(lift, parent.rect.yMin - top - margin, drop);
            window.localPosition = _position + new Vector3(x, y, 0f);
            dimmer.canvasRenderer.SetAlpha(_dimAlpha * (1f - Mathf.SmoothStep(0f, 1f, descent)));
        }

        private void OnDisable() => ResetResult();

        public void ResetResult()
        {
            if (!_showingResult) return;
            _showingResult = false;
            StopResultSound();
            window.localPosition = _position;
            window.localRotation = _rotation;
            dimmer.canvasRenderer.SetAlpha(_dimAlpha);
            instructionText.text = _instruction;
            instructionText.color = _color;
            timerText.text = _timer;
        }
    }
}
