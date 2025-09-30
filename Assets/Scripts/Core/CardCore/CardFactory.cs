using System.Collections.Generic;
using System.Linq.Expressions;
using Core.Skill;
using Tools;

namespace Core.CardCore
{
    public class CardFactory : Singleton<CardFactory>
    {
        public Dictionary<int, CardContext> cardDic = new Dictionary<int, CardContext>()
        {
            {
                1, new CardContext()
                {
                    cardId = 1,
                    cardName = "Missile",
                    cardSkills = new List<int>(){ 1, 2, -1, -1 }
                }
            }
        };

        public CardBase CreateCard(int cardId)
        {
            var cardCtx = cardDic[cardId];
            var card = new CardBase(cardCtx);

            var attackSkill = SkillManager.Instance.GetSkill(cardCtx.cardSkills[0]);
            var jumpSkill = SkillManager.Instance.GetSkill(cardCtx.cardSkills[1]);
            var hurtSkill = SkillManager.Instance.GetSkill(cardCtx.cardSkills[2]);
            var killSkill = SkillManager.Instance.GetSkill(cardCtx.cardSkills[3]);

            card.InitCard(attackSkill, hurtSkill, killSkill, jumpSkill);

            return card;
        }
    }
}