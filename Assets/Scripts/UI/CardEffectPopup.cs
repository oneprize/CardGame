using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardGame.UI
{
    // Shared by the hand, reward, shop and scrollable deck list on this Canvas.
    public sealed class CardEffectPopup : MonoBehaviour
    {
        [Serializable]
        public class Term
        {
            public string keyword;
            [TextArea(2, 4)] public string description;
        }

        [SerializeField] private Button backdrop;
        [SerializeField] private RectTransform panel;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private Term[] terms;

        public Term[] Terms => terms;
        public GameObject Overlay => backdrop.gameObject;
        public RectTransform Panel => panel;

        private void Awake()
        {
            backdrop.onClick.AddListener(Hide);
            Hide();
        }

        public void Hide() => Overlay.SetActive(false);

        public Term Match(string text, int start)
        {
            // A specific term such as 방어 무시 takes precedence over 방어.
            Term best = null;
            foreach (var term in terms)
            {
                var word = term.keyword;
                if (string.IsNullOrEmpty(word) || start + word.Length > text.Length ||
                    (best != null && best.keyword.Length >= word.Length)) continue;
                if (text[start] == word[0] && string.CompareOrdinal(text, start, word, 0, word.Length) == 0)
                    best = term;
            }
            return best;
        }

        public void Show(Term term, RectTransform card)
        {
            heading.text = term.keyword;
            body.text = term.description;
            Overlay.SetActive(true);

            // Anchor to the card, keeping the popup inside the Canvas even for edge cards.
            var area = backdrop.GetComponent<RectTransform>();
            var bounds = area.rect;
            var half = panel.rect.size * 0.5f;
            var rect = card.rect;
            Vector2 top = area.InverseTransformPoint(card.TransformPoint(new Vector2(rect.center.x, rect.yMax)));
            Vector2 bottom = area.InverseTransformPoint(card.TransformPoint(new Vector2(rect.center.x, rect.yMin)));
            const float gap = 8f;
            float y = top.y + gap + half.y;
            if (y + half.y > bounds.yMax - gap) y = bottom.y - gap - half.y;
            panel.anchoredPosition = new Vector2(
                Mathf.Clamp(top.x, bounds.xMin + half.x + gap, bounds.xMax - half.x - gap),
                Mathf.Clamp(y, bounds.yMin + half.y + gap, bounds.yMax - half.y - gap));
        }
    }
}
