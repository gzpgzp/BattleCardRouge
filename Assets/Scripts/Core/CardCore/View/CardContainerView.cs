using ResourceManger;
using UnityEngine;
using UnityEngine.UI;

namespace Core.CardCore.View
{
    public class CardContainerView : MonoBehaviour
    {
        [SerializeField] private RectTransform content;
        [SerializeField] private Text triggerTypeTxt;
        [SerializeField] private CardTriggerType triggerType;

        private CardContainer cardContainer;

        public void Init(CardContainer cardContainer)
        {
            this.cardContainer = cardContainer;
            triggerType = this.cardContainer.TriggerType;
            triggerTypeTxt.text = $"{triggerType.ToString()} trigger";

            cardContainer.AddSetCardAction(SetCard);
        }

        private void SetCard(CardBase cardBase)
        {
            var card = ResourcesManager.Instance.LoadAndInstantiate("Prefabs/View/Cards/Card", content)
                .GetComponent<CardView>();
            card.Init(cardBase);
        }

        public void SetCard(CardMoveComponent cardMoveComponent)
        {
            cardMoveComponent.transform.SetParent(content);
            cardMoveComponent.transform.localPosition = Vector3.zero;
        }
    }
}