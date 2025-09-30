using System;
using System.Collections.Generic;
using Core.Agent;
using UnityEngine;

namespace Core.Weapon
{
    public class AttackContext
    {
        public BaseCharacter attacker;
        public BaseCharacter target;
        public AttackActionContext actionCtx;
    }

    public class AttackActionContext
    {
        public int damage;
    }

    public class BodyAttack : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D box;
        
        private BaseCharacter owner;
        private AttackActionContext actionCtx;
        private HashSet<BaseCharacter> targets;

        private Action<AttackContext> attackAction;
        private AttackContext ctx;
        
        public void Init(BaseCharacter owner, AttackActionContext actionCtx, Action<AttackContext> attackAction)
        {
            targets = new HashSet<BaseCharacter>();
            this.owner = owner;
            this.actionCtx = actionCtx;
            this.attackAction = attackAction;
        }

        public void OnAttack()
        {
            box.enabled = true;
            ctx = new AttackContext()
            {
                attacker = owner,
                actionCtx = actionCtx,
            };
        }

        public void OnAttackComplete()
        {
            box.enabled = false;
            targets.Clear();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var character = other.gameObject.GetComponent<BaseCharacter>();
            if (character && !targets.Contains(character))
            {
                targets.Add(character);
                
                ctx.target = character;
                attackAction?.Invoke(ctx);
            }
        }
    }
}