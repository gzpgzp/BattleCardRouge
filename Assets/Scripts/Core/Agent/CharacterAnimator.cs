using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Agent
{
    public class CharacterAnimator : MonoBehaviour
    {
        private static readonly int Speed1 = Animator.StringToHash(Speed);
        private static readonly int Grounding = Animator.StringToHash(IsGround);
        private static readonly int Attacking = Animator.StringToHash(IsAttacking);
        private static readonly int Fall = Animator.StringToHash(IsFall);
        private static readonly int Slide1 = Animator.StringToHash(Slide);
        private static readonly int Sliding = Animator.StringToHash(IsSliding);
        private const string Speed = "Speed";
        private const string IsGround = "IsGround";
        private const string IsFall = "IsFall";
        private const string IsAttacking = "IsAttacking";
        private const string IsSliding = "IsSliding";
        private const string Slide = "Slide";

        [SerializeField] private Animator animator;

        public void UpdateAnim(float speed, bool isGround, bool isAttacking, bool isFall, bool isSliding)
        {
            animator.SetFloat(Speed1, Mathf.Abs(speed));
            animator.SetBool(Grounding, isGround);
            animator.SetBool(Attacking, isAttacking);
            animator.SetBool(Fall, isFall);
            animator.SetBool(Sliding, isSliding);
        }

        public void SetSlide()
        {
            animator.SetTrigger(Slide1);
        }
    }
}