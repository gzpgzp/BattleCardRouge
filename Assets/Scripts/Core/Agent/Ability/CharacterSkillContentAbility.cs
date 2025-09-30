using System.Collections.Generic;
using Core.CardCore;
using Core.Skill;
using MoreMountains.CorgiEngine;
using UnityEngine;

namespace Core.Agent.Ability
{
    public class SkillContentContext
    {
        public List<CardTriggerType> CardTriggers;
    }

    public class CharacterSkillContentAbility : CharacterAbility
    {
        private CardsPanel cardsPanel;
        private CharacterController characterController;

        protected override void Initialization()
        {
            base.Initialization();
            characterController = GetComponent<CharacterController>();
        }

        public void InitBattleCharacter(SkillContentContext skillContentContext)
        {
            var triggerTypes = skillContentContext.CardTriggers;
            
            var cardContainers = new List<CardContainer>();
            foreach (var triggerType in triggerTypes)
            {
                var cardContainer = new CardContainer();
                cardContainer.Init(triggerType,this);
                cardContainers.Add(cardContainer);
            }
            cardsPanel = new CardsPanel();
            cardsPanel.InitCardContainers(cardContainers);
        }

        public void OnGetCard(CardBase card)
        {
            cardsPanel.GetCard(card);
        }

        public Camp GetCamp()
        {
            return characterController.GetCamp();
        }
    }
}