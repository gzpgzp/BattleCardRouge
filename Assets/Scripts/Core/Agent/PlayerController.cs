using System;
using System.Collections.Generic;
using Core.CardCore;
using Core.Skill;
using Core.Weapon;
using UnityEngine;
using View;

namespace Core.Agent
{
    // todo: controller不应该继承character
    public class PlayerController : BaseCharacter
    {
        // 攻击相关
        [SerializeField] private BodyAttack bodyWeapon;

        private CardsPanel cardsPanel;

        private Action attackAction;
        private Action jumpAction;
        private Action killAction;
        private Action hurtAction;

        public override void Init(CharacterContext ctx)
        {
            base.Init(ctx);

            InitCardPanel();
            InitWeapon();
            InitPlayer(new PlayerCharacterContext()
            {
                cardTriggerTypes = new List<CardTriggerType>()
                    { CardTriggerType.Attack, CardTriggerType.Jump, CardTriggerType.Hurt, CardTriggerType.Kill }
            });
        }
        
        public void InitPlayer(PlayerCharacterContext ctx)
        {
            var triggerTypes = ctx.cardTriggerTypes;
            var cardContainers = new List<CardContainer>();
            foreach (var triggerType in triggerTypes)
            {
                var cardContainer = new CardContainer();
                // cardContainer.Init(triggerType,this);
                cardContainers.Add(cardContainer);
            }
            cardsPanel.InitCardContainers(cardContainers);
        }

        private void InitWeapon()
        {
            var attackCtx = new AttackActionContext() { damage = 1 };
            bodyWeapon.Init(this, attackCtx, Attack);
        }

        private void InitCardPanel()
        {
            cardsPanel = new CardsPanel();
            cardsPanel.InitAction(UpdateAction);
        }

        protected override void OnHealthChange()
        {
            // PlayerHealthEvent.Trigger(health.HealthPoints,health.MaxHealthPoints,false);
        }

        private void UpdateAction(Action attackAction, Action jumpAction, Action hurtAction, Action killAction)
        {
            this.attackAction = attackAction;
            this.jumpAction = jumpAction;
            this.hurtAction = hurtAction;
            this.killAction = killAction;
        }

        private void OnGetCard(CardBase card)
        {
            cardsPanel.GetCard(card);
        }

        private void Update()
        {
            if (Input.GetButtonDown("Jump") && jumpCount > 0)
            {
                jumpPressed = true;
            }

            if (Input.GetKey("j"))
            {
                attackPressed = true;
            }

            if (Input.GetKey(KeyCode.LeftShift))
            {
                slidePressed = true;
            }

            isFall = rb.velocity.y < 0;

            anim.UpdateAnim(horizontalMove, isGround, isAttacking, isFall, isSliding);
        }

        protected override void FixedUpdate()
        {
            base.FixedUpdate();
            
            if (isHurt)
            {
                return;
            }

            if (isSliding)
            {
                horizontalMove = transform.localScale.x;
                rb.velocity = new Vector2(horizontalMove * ctx.dashSpeed, rb.velocity.y);
                return;
            }

            if (slidePressed)
            {
                Slide();
                isSliding = true;
                return;
            }

            if (attackPressed)
            {
                AttackCheck();
            }

            GroundMove();
            Jump();
        }

        protected override void Jump()
        {
            if (isGround)
            {
                jumpCount = ctx.maxJumpCount;
            }

            if (jumpPressed && isGround)
            {
                rb.velocity = new Vector2(rb.velocity.x, ctx.jumpForce);
                jumpCount--;
                jumpPressed = false;
                jumpAction?.Invoke();
            }
            else if (jumpPressed && jumpCount > 0 && !isGround)
            {
                rb.velocity = new Vector2(rb.velocity.x, ctx.jumpForce);
                jumpCount--;
                jumpPressed = false;
                jumpAction?.Invoke();
            }
        }

        // todo: 
        private void Attack(AttackContext ctx)
        {
            
        }

        private void AttackCheck()
        {
            if (attackPressed && !isAttacking)
            {
                attackAction?.Invoke();
                bodyWeapon.OnAttack();
                isAttacking = true;
                attackPressed = false;
            }
        }

        private void AttackActionComplete()
        {
            bodyWeapon.OnAttackComplete();
            isAttacking = false;
            attackPressed = false;
        }

        private void SlideComplete()
        {
            isSliding = false;
            slidePressed = false;
        }

        protected override void AnimationEvent(AnimationContext ctx)
        {
            if (ctx.strParam == "AttackComplete")
            {
                AttackActionComplete();
            }
            else if (ctx.strParam == "SlideComplete")
            {
                SlideComplete();
            }
        }
    }
}