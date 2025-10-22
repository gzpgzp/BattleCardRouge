using System;
using Core.Agent.Ability;
using UnityEngine;

namespace Core.Agent.Enemy
{
    public class RetroBoss : CharacterController
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                MyCharacter?.FindAbility<CharacterSkillContentAbility>().UseSkill();
            }
        }
    }
}