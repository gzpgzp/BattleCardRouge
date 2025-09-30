using System;
using System.Collections.Generic;
using Core.CardCore.View;
using View;

namespace Core.CardCore
{
    public class CardsPanel
    {
        private List<CardContainer> cardContainers = new List<CardContainer>();
        private Action attackAction;
        private Action jumpAction;
        private Action hurtAction;
        private Action killAction;
        private Action<Action, Action, Action, Action> updateAction;

        public void InitCardContainers(List<CardContainer> cardContainers)
        {
            this.cardContainers = cardContainers;
            AddCardContainerEvent.Trigger(cardContainers);
        } 

        public void UpdateContainer()
        {
            attackAction = () => { };
            jumpAction = () => { };
            hurtAction = () => { };
            killAction = () => { };

            foreach (var cardContainer in cardContainers)
            {
                if (cardContainer.CheckEmpty())
                {
                    break;
                }

                if (cardContainer.TriggerType == CardTriggerType.Attack)
                {
                    attackAction += cardContainer.Trigger();
                }
                else if (cardContainer.TriggerType == CardTriggerType.Jump)
                {
                    jumpAction += cardContainer.Trigger();
                }
                else if (cardContainer.TriggerType == CardTriggerType.Hurt)
                {
                    hurtAction += cardContainer.Trigger();
                }
                else if (cardContainer.TriggerType == CardTriggerType.Kill)
                {
                    killAction += cardContainer.Trigger();
                }
            }
            
            updateAction?.Invoke(attackAction,jumpAction,hurtAction,killAction);
        }

        public void InitAction(Action<Action,Action,Action,Action> updateAction)
        {
            this.updateAction = updateAction;
        }

        public void GetCard(CardBase card)
        {
            var emptyContainer = GetFreeCardContainer();
            if (emptyContainer != null)
            {
                emptyContainer.SetCard(card);
                UpdateContainer();
            }
            else
            {
                OnCardContainerAllBusy();
            }
        }

        private CardContainer GetFreeCardContainer()
        {
            foreach (var cardContainer in cardContainers)
            {
                if (cardContainer.CheckEmpty())
                {
                    return cardContainer;
                }
            }

            return null;
        }

        private void OnCardContainerAllBusy()
        {
        }
    }
}