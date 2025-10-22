using System;
using System.Collections.Generic;
using System.Linq;
using Core.Agent;
using Core.Agent.Ability;
using Tools;
using UnityEngine;

namespace Core.Skill
{
    public class SkillManager : Singleton<SkillManager>
    {
        public Dictionary<int, SkillBase> skills = new Dictionary<int, SkillBase>()
        {
            { 1, new Skill01() },
            { 2, new Skill02() },
            { 3, new Skill03() }
        };

        public SkillBase GetSkill(int skillId)
        {
            if (skills.TryGetValue(skillId, out var skill))
            {
                return skill;
            }

            return null;
        }

        public List<CharacterSkillContentAbility> GetCharacterInBoxRange(Vector2 basePos, Vector2 boxSize,
            Camp camp = Camp.All)
        {
            Collider2D[] enemies = new Collider2D[32];
            var cnt = SkillTool.OverlapBoxCollidables(basePos, boxSize, 0, 1, enemies);
            var targets = new List<CharacterSkillContentAbility>();
            if (cnt == 0)
            {
                return targets;
            }

            foreach (var enemy in enemies)
            {
                if (enemy == null)
                {
                    break;
                }

                var character = enemy.GetComponent<CharacterSkillContentAbility>();
                if (character)
                {
                    targets.Add(character);
                }
            }

            return targets.FilterByCampMask(c => c.MyCamp, camp);
        }
    }
}