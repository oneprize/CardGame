using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CardGame.UI
{
    [RequireComponent(typeof(Button))]
    public class CardPortrait : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Image illustration;
        public Sprite alternate;
        public GameObject glow;
        public float hoverScale = 1.08f;
        bool hovered;
        Button button;
        Vector3 original;

        public void SetCard(int cost, bool playable)
        {
            if (cost >= 2 && alternate) illustration.sprite = alternate;
            if (glow) glow.SetActive(playable);
        }

        void Awake()
        {
            button = GetComponent<Button>();
            original = transform.localScale;
        }

        public void OnPointerEnter(PointerEventData data) => hovered = true;
        public void OnPointerExit(PointerEventData data) => hovered = false;
        void OnDisable()
        {
            hovered = false;
            transform.localScale = original;
        }

        void Update()
        {
            var target = hovered && button.IsInteractable() ? original * hoverScale : original;
            if (transform.localScale != target)
                transform.localScale = Vector3.MoveTowards(transform.localScale, target, Time.unscaledDeltaTime * 1.6f);
        }
    }
}
