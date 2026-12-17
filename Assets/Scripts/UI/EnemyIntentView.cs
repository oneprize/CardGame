using CardGame.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace CardGame.UI
{
    // Two independent layouts keep the sword's side label and the shield's inset
    // label editable in the prefab. Other actions use a single glyph.
    public sealed class EnemyIntentView : MonoBehaviour
    {
        [SerializeField] private GameObject attack;
        [SerializeField] private Text damage;
        [SerializeField] private GameObject defense;
        [SerializeField] private Text block;
        [SerializeField] private Image special;
        [SerializeField] private Sprite negate;
        [SerializeField] private Sprite summon;
        [SerializeField] private Sprite split;
        [SerializeField] private Sprite wait;

        public void Show(EnemyTurnAction? action, int amount)
        {
            bool strikes = action == EnemyTurnAction.Attack || action == EnemyTurnAction.AttackCharge;
            bool guards = action == EnemyTurnAction.Defend;
            attack.SetActive(strikes);
            defense.SetActive(guards);
            special.gameObject.SetActive(!strikes && !guards);

            if (strikes) damage.text = amount.ToString();
            else if (guards) block.text = amount.ToString();
            else
            {
                switch (action)
                {
                    case EnemyTurnAction.ShieldNegate: special.sprite = negate; break;
                    case EnemyTurnAction.Summon: special.sprite = summon; break;
                    case EnemyTurnAction.Split: special.sprite = split; break;
                    default: special.sprite = wait; break;
                }
            }
        }
    }
}
