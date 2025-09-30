using System;
using System.Collections;
using System.Collections.Generic;
using Core.Skill;
using Tools;
using UnityEngine;

namespace Core.Agent
{
    public class BaseCharacter : MonoBehaviour
    {
        [SerializeField] protected CharacterAnimator anim;
        [SerializeField] protected AnimationHelper helper;

        // 移动组件
        [Header("移动组件")] [SerializeField] protected Rigidbody2D rb;
        [SerializeField] protected Transform groundCheck;
        [SerializeField] protected LayerMask ground;

        [SerializeField] private Camp camp;
        
        public CharacterContext CharacterContext
        {
            get => ctx;
        }

        protected CharacterContext ctx;

        protected bool attackPressed;

        // 跳跃 
        protected int jumpCount;
        protected bool jumpPressed;
        protected bool slidePressed;

        // 动画参数
        protected float horizontalMove;
        protected bool isHurt;
        protected bool isSliding;
        protected bool isGround;
        protected bool isAttacking;
        protected bool isFall;

        private Action onHealthChange;
        
        private void Start()
        {
            ctx = new CharacterContext();
            ctx.speed = 6;
            ctx.jumpForce = 6;
            ctx.maxJumpCount = 1;
            ctx.dashSpeed = 10;
            ctx.health = 11;
            ctx.camp = camp;
            Init(ctx);
        }

        public virtual void Init(CharacterContext ctx)
        {
            helper.SetAction(AnimationEvent);
            InitAbility();
        }

        protected void InitAbility()
        {
            // health = new Health();
            // health.Init(ctx.health,onHealthChange);
        }

        public void TakeDamage(int damage)
        {
            // var isDead = health.TakeDamage(damage);
            // if (isDead)
            // {
            //     OnDead();
            //     Debug.Log(gameObject.name + " is dead");
            // }
        }

        private void OnDead()
        {
            var obj = AfxManager.Instance.GetAfx(AfxName.BloodExplosion);
            obj.transform.position = transform.position;
            Destroy(gameObject);
        }

        public void OnHurt()
        {
            
        }

        protected virtual void OnHealthChange()
        {
            
        }

        protected virtual void FixedUpdate()
        {
            isGround = Physics2D.OverlapCircle(groundCheck.position, 0.1f, ground);
            Physics2D.OverlapCircleAll(groundCheck.position, 0.2f, ground);
        }

        #region action

        public void DoForce(Vector3 force)
        {
            rb.AddForce(force, ForceMode2D.Impulse);
        }

        protected virtual void Jump()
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
            }
            else if (jumpPressed && jumpCount > 0 && !isGround)
            {
                rb.velocity = new Vector2(rb.velocity.x, ctx.jumpForce);
                jumpCount--;
                jumpPressed = false;
            }
        }

        protected void GroundMove()
        {
            horizontalMove = Input.GetAxisRaw("Horizontal");
            rb.velocity = new Vector2(horizontalMove * ctx.speed, rb.velocity.y);
            if (horizontalMove != 0)
            {
                transform.localScale = new Vector3(horizontalMove, 1, 1);
            }
        }

        protected void Slide()
        {
            anim.SetSlide();
        }

        protected virtual void AnimationEvent(AnimationContext ctx)
        {
            
        }

        #endregion
    }
}