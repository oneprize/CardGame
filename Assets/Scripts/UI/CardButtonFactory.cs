using System;
using UnityEngine;
using UnityEngine.UI;
using CardGame.Cards;

namespace CardGame.UI
{
    public static class CardButtonFactory
    {
        static string Family(CardType type)
        {
            switch (type)
            {
                case CardType.Attack:
                case CardType.AttackAll:
                    return "Attack";
                case CardType.Defense:
                case CardType.Barricade:
                case CardType.BlockMultiply:
                case CardType.DefendAndWeaken:
                case CardType.DefendAndAttack:
                case CardType.DefendAndEnfeeble:
                case CardType.DefendPerEnemy:
                    return "Defense";
                case CardType.Poison:
                case CardType.PoisonAura:
                case CardType.PoisonBounce:
                case CardType.PoisonMultiply:
                case CardType.PoisonExplode:
                    return "Poison";
                default:
                    return "Skill";
            }
        }

        public enum View { Hand, Reward, Shop, Deck }

        public static GameObject Create(CardData card, View view, bool interactable, Action onClick)
        {
            string id = view == View.Deck ? "DeckRow" : view.ToString() + Family(card.cardType);
            var prefab = Resources.Load<GameObject>("CardUI/" + id);
            if (!prefab) throw new InvalidOperationException("Missing CardUI prefab " + id);
            var root = UnityEngine.Object.Instantiate(prefab);
            root.name = card.displayName;
            var button = root.GetComponent<Button>();
            button.interactable = interactable;
            if (onClick != null) button.onClick.AddListener(() => onClick());

            if (view == View.Deck)
            {
                string family = Family(card.cardType);
                foreach (Transform child in root.transform)
                    if (child.TryGetComponent<Image>(out var image))
                    {
                        child.gameObject.SetActive(child.name == family);
                        if (card.icon && child.name == family) image.sprite = card.icon;
                    }
                root.transform.Find("Cost").GetComponent<Text>().text = $"에너지 {card.cost}";
            }
            else
            {
                root.transform.Find("Name").GetComponent<Text>().text = card.displayName;
                root.transform.Find("Cost gem/Energy").GetComponent<Text>().text = card.cost.ToString();
                root.transform.Find("Label").GetComponent<Text>().text = card.GetStatsText();
                var portrait = root.GetComponent<CardPortrait>();
                portrait.SetCard(card.cost, interactable);
                if (card.icon) portrait.illustration.sprite = card.icon;
                if (!interactable)
                {
                    var group = root.AddComponent<CanvasGroup>();
                    group.alpha = 0.62f;
                }
            }
            return root;
        }
    }
}
