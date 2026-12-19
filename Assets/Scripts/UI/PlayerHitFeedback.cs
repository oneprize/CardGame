using UnityEngine;
using UnityEngine.UI;

namespace CardGame.UI
{
    // The fight is a screen-space overlay. Move its common parent, keeping the red rim stationary.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PlayerHitFeedback : MaskableGraphic
    {
        [SerializeField] private RectTransform battle;
        [SerializeField, Range(0f, 10f)] private float shakeDistance = 4.5f;
        [SerializeField, Range(0f, 0.45f)] private float shakeDuration = 0.18f;
        [SerializeField, Range(0f, 0.45f)] private float flashDuration = 0.32f;
        [SerializeField, Range(0.05f, 0.35f)] private float edgeWidth = 0.19f;

        private bool _active;
        private float _started;
        private Vector2 _restPosition;
        private Vector3 _restScale;

        public float Duration => Mathf.Max(shakeDuration, flashDuration);

        protected override void OnEnable()
        {
            base.OnEnable();
            raycastTarget = false;
            canvasRenderer.SetAlpha(0f);
        }

        protected override void OnDisable()
        {
            Stop();
            base.OnDisable();
        }

        public void Play()
        {
            _started = Time.unscaledTime;
            Sample(0f);
        }

        private void Update()
        {
            if (_active && Application.isPlaying)
                Sample(Time.unscaledTime - _started);
        }

        // Also used by the Scene view preview. Retriggers share the original rest pose.
        public void Sample(float seconds)
        {
            if (!isActiveAndEnabled || !battle || seconds >= Duration)
            {
                Stop();
                return;
            }
            if (!_active)
            {
                _restPosition = battle.anchoredPosition;
                _restScale = battle.localScale;
                _active = true;
            }

            float t = shakeDuration > 0f ? Mathf.Clamp01(seconds / shakeDuration) : 1f;
            float amplitude = shakeDistance * (1f - t) * (1f - t);
            float phase = t * Mathf.PI * 5f;
            var kick = new Vector2(Mathf.Cos(phase), -0.65f * Mathf.Cos(phase * 0.74f));
            battle.anchoredPosition = _restPosition + kick * amplitude;

            // Overscan by just enough to keep the background covering the viewport.
            var size = battle.rect.size;
            float margin = Mathf.Max(1f / Mathf.Max(1f, size.x), 0.65f / Mathf.Max(1f, size.y));
            battle.localScale = _restScale * (1f + 2f * amplitude * margin);

            float fade = flashDuration > 0f ? Mathf.Clamp01(seconds / flashDuration) : 1f;
            canvasRenderer.SetAlpha(1f - Mathf.SmoothStep(0f, 1f, fade));
        }

        public void Stop()
        {
            if (!_active) return;
            if (battle)
            {
                battle.anchoredPosition = _restPosition;
                battle.localScale = _restScale;
            }
            canvasRenderer.SetAlpha(0f);
            _active = false;
        }

        // A soft border with stronger corners. The interior is completely transparent.
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;
            const int steps = 10;
            const int stride = 2 * (steps + 1);
            for (int y = 0; y < stride; y++)
            {
                float v = Mathf.Min(y, stride - 1 - y) / (float)steps;
                float fy = (1f - v) * (1f - v);
                float py = y <= steps ? rect.yMin + v * edgeWidth * rect.height
                                      : rect.yMax - v * edgeWidth * rect.height;
                for (int x = 0; x < stride; x++)
                {
                    float u = Mathf.Min(x, stride - 1 - x) / (float)steps;
                    float fx = (1f - u) * (1f - u);
                    float px = x <= steps ? rect.xMin + u * edgeWidth * rect.width
                                          : rect.xMax - u * edgeWidth * rect.width;
                    var tint = color;
                    tint.a *= 0.78f * (fx + fy) - 0.56f * fx * fy;
                    int i = mesh.currentVertCount;
                    mesh.AddVert(new Vector2(px, py), tint, Vector2.zero);
                    if (x == 0 || y == 0) continue;
                    mesh.AddTriangle(i - stride - 1, i - 1, i);
                    mesh.AddTriangle(i - stride - 1, i, i - stride);
                }
            }
        }
    }
}
