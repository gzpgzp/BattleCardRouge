using System;
using Core.Agent;
using Core.Agent.Ability;
using Tools;

namespace Core.CardCore
{
    public class CardContainer
    {
        private Action<CardBase> onSetCard;
        private CardTriggerType triggerType;
        private CardBase card = null;
        private CharacterSkillContentAbility owner;
        
        public CardTriggerType TriggerType
        {
            get => triggerType;
        }

        public void Init(CardTriggerType triggerType,CharacterSkillContentAbility owner)
        {
            this.triggerType = triggerType;
            this.owner = owner;
        }

        public void AddSetCardAction(Action<CardBase> action)
        {
            onSetCard += action;
        }

        public void SetCard(CardBase card)
        {
            this.card = card;
            card.SetOwner(owner);
            onSetCard?.Invoke(card);
        }

        public bool CheckEmpty()
        {
            return card == null;
        }

        public Action Trigger()
        {
            return card.GetAction(triggerType);
        }
    }
}