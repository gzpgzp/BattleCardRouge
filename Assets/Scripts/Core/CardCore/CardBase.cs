using System;
using System.Text;
using Core.Agent;
using Core.Agent.Ability;
using Core.Skill;

namespace Core.CardCore
{
    public class CardBase
    {
        protected CardContext ctx;
        private SkillBase attackSkill;
        private SkillBase hurtSkill;
        private SkillBase killSkill;
        private SkillBase jumpSkill;

        public CardContext CardContext
        {
            get => ctx;
        }

        public CardBase(CardContext ctx)
        {
            this.ctx = ctx;
        }

        public void InitCard(SkillBase attackSkill, SkillBase hurtSkill, SkillBase killSkill, SkillBase jumpSkill)
        {
            this.attackSkill = attackSkill;
            this.hurtSkill = hurtSkill;
            this.killSkill = killSkill;
            this.jumpSkill = jumpSkill;
        }

        public void SetOwner(CharacterSkillContentAbility owner)
        {
            if (attackSkill != null)
            {
                attackSkill.SetOwner(owner);
            }

            if (hurtSkill != null)
            {
                hurtSkill.SetOwner(owner);
            }

            if (killSkill != null)
            {
                killSkill.SetOwner(owner);
            }

            if (jumpSkill != null)
            {
                jumpSkill.SetOwner(owner);
            }
        }

        public string GetDescription()
        {
            var sb = new StringBuilder();
            if (attackSkill != null)
            {
            }

            if (hurtSkill != null)
            {
            }

            if (killSkill != null)
            {
            }

            if (jumpSkill != null)
            {
            }

            return sb.ToString();
        }

        public Action GetAction(CardTriggerType triggerType)
        {
            switch (triggerType)
            {
                case CardTriggerType.Attack:
                    if (attackSkill == null)
                    {
                        return null;
                    }

                    return attackSkill.OnTrigger;
                case CardTriggerType.Jump:
                    if (jumpSkill == null)
                    {
                        return null;
                    }

                    return jumpSkill.OnTrigger;
                case CardTriggerType.Hurt:
                    if (hurtSkill == null)
                    {
                        return null;
                    }

                    return hurtSkill.OnTrigger;
                case CardTriggerType.Kill:
                    if (killSkill == null)
                    {
                        return null;
                    }

                    return killSkill.OnTrigger;
            }

            return null;
        }
    }
}