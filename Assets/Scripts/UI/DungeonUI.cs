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
            public Image remaining;
            public Image track;
            public Text caption;
            public GameObject marker;
            public Color selectedColor = new Color32(255,218,131,255);

            public void Bind()
            {
                var health = slot.GetComponent<CombatantHealth>();
                Color normal = track.color;
                health.OnChanged += () =>
                {
                    remaining.fillAmount = (float)health.CurrentHP / Mathf.Max(1, health.MaxHP);
                    caption.text = $"{health.CurrentHP}/{health.MaxHP}";
                };
                slot.SelectionChanged += selected =>
                {
                    marker.SetActive(selected);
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
