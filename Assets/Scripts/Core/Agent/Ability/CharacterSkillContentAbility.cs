using System.Collections.Generic;
using Core.Skill;
using MoreMountains.CorgiEngine;
using UnityEngine;

namespace Core.Agent.Ability
{
    public class CharacterSkillContentAbility : CharacterAbility
    {
        [SerializeField] private List<int> skillIds = new List<int>();

        private List<SkillBase> skills = new List<SkillBase>();

        public CharacterController characterController { private set; get; }

        protected override void Initialization()
        {
            base.Initialization();
            characterController = GetComponent<CharacterController>();

            InitSkill();
        }

        public Camp MyCamp => characterController.MyCamp;
        public Camp EnemyCamp => characterController.EnemyCamp;
        public Camp FriendCamp => characterController.FriendCamp;

        private void InitSkill()
        {
            foreach (var id in skillIds)
            {
                var skill = SkillManager.Instance.GetSkill(id);
                skill.SetOwner(this);
                skills.Add(skill);
            }
        }

        private void UpdateSkill()
        {
        }

        public void UseSkill()
        {
            skills.ForEach(skill => { skill.Trigger(); });
        }
    }
}