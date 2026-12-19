using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CardGame.Drawing
{
    // Runs one on-demand drawing challenge (as opposed to DrawingRoundController, which auto-cycles
    // a fixed shape sequence for the M1 standalone demo). A caller supplies the shape/time/threshold
    // per attempt - this is what lets combat drive the challenge per card.
    //
    // Shown as a real UI popup (white card panel, drawn with the *UI counterparts of the guide/input
    // components) instead of a dim over a world-space LineRenderer - a UI Image/Panel would otherwise
    // render on top of and hide a world-space line, since Screen Space - Overlay canvases always
    // composite after the camera's scene render.
    public class DrawChallengeController : MonoBehaviour
    {
        [SerializeField] private GuideShapeViewUI guideView;
        [SerializeField] private DrawInputCaptureUI inputCapture;

        [SerializeField] private DrawChallengePopup popup;

        private Coroutine _closing;

        public event Action<float> OnTimeRemainingChanged;

        private Action<bool, float> _onComplete;
        private float _timeRemaining;
        private float _successThreshold;
        private bool _active;

        public bool IsActive => _active;

        private void Awake()
        {
            inputCapture.OnDrawEnded += HandleDrawEnded;
        }

        private void OnDestroy()
        {
            inputCapture.OnDrawEnded -= HandleDrawEnded;
        }

        public void BeginChallenge(GuideShapeType shape, float timeLimit, float successThreshold, Action<bool, float> onComplete, string cardLabel = null)
        {
            if (_closing != null)
            {
                StopCoroutine(_closing);
                _closing = null;
            }
            _onComplete = onComplete;
            _successThreshold = successThreshold;

            popup.Show(cardLabel, timeLimit);

            guideView.ShowShape(shape);
            inputCapture.ClearVisual();
            inputCapture.SetInputEnabled(true);

            _timeRemaining = timeLimit;
            _active = true;
        }

        private void Update()
        {
            if (!_active) return;

            _timeRemaining -= Time.deltaTime;
            float remaining = Mathf.Max(_timeRemaining, 0f);
            OnTimeRemainingChanged?.Invoke(remaining);
            popup.SetTime(remaining);

            if (_timeRemaining <= 0f)
                Finish(false, 0f);
        }

        private void HandleDrawEnded(List<Vector2> drawnPoints)
        {
            if (!_active) return;
            float score = ShapeMatcher.Score(guideView.Points, drawnPoints);
            Finish(score >= _successThreshold, score);
        }

        private void Finish(bool success, float score)
        {
            _active = false;
            inputCapture.SetInputEnabled(false);
            guideView.Hide();

            popup.ShowResult(success, score);
            _closing = StartCoroutine(CloseAfterResult(success, score));
        }

        private IEnumerator CloseAfterResult(bool success, float score)
        {
            float duration = popup.Duration;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                popup.SampleResult(elapsed / duration);
                yield return null;
            }

            popup.gameObject.SetActive(false);
            _closing = null;
            var callback = _onComplete;
            _onComplete = null;
            callback?.Invoke(success, score);
        }
    }
}
