using Core.Agent;
using Core.Agent.Ability;

namespace Core.Skill
{
    public abstract class SkillBase
    {
        public SkillManager skillManager;
        public int skillId { get; set; }
        protected CharacterSkillContentAbility owner;

        public void SetOwner(CharacterSkillContentAbility owner)
        {
            this.owner = owner;
            OnEquip();
        }

        public abstract void OnEquip();
        public abstract void OnUnEquip();
        public abstract void Trigger();
    }
}