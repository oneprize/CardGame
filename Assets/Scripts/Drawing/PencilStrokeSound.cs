using UnityEngine;

namespace CardGame.Drawing
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class PencilStrokeSound : MonoBehaviour
    {
        [SerializeField] private DrawInputCaptureUI input;
        [SerializeField] private AudioClip paper;
        [SerializeField, Range(0f, 1f)] private float volume = 0.48f;
        [SerializeField, Range(80f, 900f)] private float speedScale = 285f;
        [SerializeField, Range(0f, 0.25f)] private float pitchRange = 0.15f;
        [SerializeField, Range(0.025f, 0.18f)] private float release = 0.075f;

        private Voice _voice;
        private bool _tracking;
        private Vector2 _previous;

        private void OnEnable() => _voice = new Voice(this, GetComponent<AudioSource>());

        private void LateUpdate()
        {
            bool down = input && input.isActiveAndEnabled && input.IsDrawing;
            float dt = Time.unscaledDeltaTime;
            float speed = 0f;
            if (down)
            {
                Vector2 point = input.StrokePosition;
                if (_tracking && dt > 0f)
                    speed = Vector2.Distance(point, _previous) / dt;
                _previous = point;
            }
            _tracking = down;
            _voice.Step(speed, down, dt);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) ResetStroke();
        }

        private void OnDisable() => ResetStroke();

        private void ResetStroke()
        {
            _tracking = false;
            _voice?.Stop();
        }

        // The Inspector preview drives the same loop and envelopes on a temporary source.
        public sealed class Voice
        {
            private readonly PencilStrokeSound _settings;
            private readonly AudioSource _source;
            private float _level;
            private float _quietTime;
            private bool _running;

            public Voice(PencilStrokeSound settings, AudioSource source)
            {
                _settings = settings;
                _source = source;
                _source.playOnAwake = false;
                _source.loop = true;
                _source.spatialBlend = 0f;
                _source.volume = 0f;
                _source.clip = settings.paper;
            }

            public void Step(float speed, bool down, float dt)
            {
                if (!_source.isActiveAndEnabled || !_source.clip || dt <= 0f) return;

                if (down && speed > 0f)
                {
                    _quietTime = 0f;
                    float pressure = Mathf.Sqrt(1f - Mathf.Exp(-speed / _settings.speedScale));
                    float pitch = 1f + _settings.pitchRange * (2f * pressure - 1f);
                    if (!_running)
                    {
                        // Vary the starting grain without affecting the deck's random sequence.
                        var clip = _source.clip;
                        _source.timeSamples = (int)(AudioSettings.dspTime * clip.frequency % clip.samples);
                        _source.pitch = pitch;
                        _source.Play();
                        _running = true;
                    }
                    float target = Mathf.Lerp(0.18f, 1f, pressure);
                    float response = target > _level ? 0.015f : 0.045f;
                    _level = Mathf.Lerp(_level, target, 1f - Mathf.Exp(-dt / response));
                    _source.pitch = Mathf.Lerp(_source.pitch, pitch, 1f - Mathf.Exp(-dt / 0.045f));
                }
                else
                {
                    if (!_running) return;
                    _quietTime += dt;
                    // A slow stroke can have several frames between single-pixel movements.
                    if (down && _quietTime < 0.055f) return;
                    _level = Mathf.MoveTowards(_level, 0f, dt / _settings.release);
                    if (_level <= 0f)
                    {
                        Stop();
                        return;
                    }
                }
                _source.volume = _level * _settings.volume;
            }

            public void Stop()
            {
                _running = false;
                _level = 0f;
                _quietTime = 0f;
                if (!_source) return;
                _source.volume = 0f;
                _source.Stop();
            }
        }
    }
}
