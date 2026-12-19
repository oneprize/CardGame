using CardGame.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace CardGame.UI
{
    // Lives on the health track, which stays active even when the shield is hidden.
    public sealed class BlockView : MonoBehaviour
    {
        [SerializeField] private CombatantHealth health;
        [SerializeField] private Outline border;
        [SerializeField] private Image shield;
        [SerializeField] private Text amount;

        public Outline Border => border;
        public Image Shield => shield;
        public Text Amount => amount;

        private void OnEnable()
        {
            health.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            health.OnChanged -= Refresh;
        }

        private void Refresh()
        {
            int block = health.Block;
            amount.text = block > 0 ? block.ToString() : string.Empty;
            SetVisible(block > 0);
        }

        public void SetVisible(bool visible)
        {
            border.enabled = visible;
            shield.gameObject.SetActive(visible);
        }
    }
}
