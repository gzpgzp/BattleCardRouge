using MoreMountains.CorgiEngine;
using UnityEngine;

namespace Core.Agent.Ability
{
    public class CharacterNormalAttack : CharacterAbility
    {
        [Header("Attack Settings")] public int damage = 1;
        public float attackDuration = 0.2f;

        private bool isAttacking;

        protected override void HandleInput()
        {
            
        }
    }
}