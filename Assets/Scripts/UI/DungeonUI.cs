using UnityEngine;
using UnityEngine.UI;
using CardGame.Combat;

namespace CardGame.UI
{
    // The scenes own all styling and layout. Only game state changes at runtime.
    public sealed class DungeonUI : MonoBehaviour
    {
        [System.Serializable]
        public class EnemyBar
        {
            public EnemySlotView slot;
            public RectTransform remaining;
            public Image track;
            public Text caption;
            public GameObject marker;
            public Color selectedColor = new Color32(255,218,131,255);

            public void Bind()
            {
                var health = slot.GetComponent<CombatantHealth>();
                float fullWidth = remaining.rect.width;
                Color normal = track.color;
                health.OnChanged += () =>
                {
                    float fraction = (float)health.CurrentHP / Mathf.Max(1, health.MaxHP);
                    remaining.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fullWidth * fraction);
                };
                slot.SelectionChanged += selected =>
                {
                    marker.SetActive(selected);
                    if (slot.Data != null && caption)
                    {
                        caption.text = $"{slot.Data.displayName}   {health.CurrentHP}/{health.MaxHP}";
                        caption.color = selected ? selectedColor : Color.white;
                    }
                    track.color = selected ? selectedColor : normal;
                };
                marker.SetActive(false);
            }
        }

        [SerializeField] EnemyBar[] enemyBars;
        [SerializeField] GameObject[] panels;

        void Awake()
        {
            // An open panel in the editor should not skip the normal start sequence.
            foreach (var panel in panels)
                if (panel) panel.SetActive(false);
#if UNITY_EDITOR
            // EditorOnly instances are stripped automatically from player builds.
            foreach (var item in GetComponentsInChildren<Transform>(true))
                if (item.CompareTag("EditorOnly")) item.gameObject.SetActive(false);
#endif
            foreach (var bar in enemyBars) bar.Bind();
        }
    }
}
