using System;
using DG.Tweening;
using MoreMountains.CorgiEngine;
using UnityEngine;
using UnityTimer;

namespace Core.Skill
{
    // 蓄力冲撞
    public class Skill03 : SkillBase
    {
        private int chargeTime = 2;
        private float ramSpeed = 20f; // 冲撞速度
        private Vector2 detecteRange = new Vector2(15f, 15f);
        private CharacterHorizontalMovement horizontalMovement;
        
        public override void OnEquip()
        {
            horizontalMovement = owner.GetComponentInParent<Character>()?.FindAbility<CharacterHorizontalMovement>(); // 好像两个系统有点冲突
        }

        public override void OnUnEquip()
        {
            
        }

        public override void Trigger()
        {
            var enemies =
                SkillManager.Instance.GetCharacterInBoxRange(owner.transform.position, detecteRange,
                    owner.EnemyCamp);

            int dir = 1;
            if (enemies.Count > 0)
            {
                dir = enemies[0].transform.position.x - owner.transform.position.x > 0 ? 1 : -1;    
            }
            
            Charge(dir,Ram);
        }

        private void Charge(int faceDir, Action onCompleteAction)
        {
            horizontalMovement.SetHorizontalMove(faceDir);
            owner.transform.DOShakePosition(chargeTime,randomnessMode:ShakeRandomnessMode.Full).OnComplete(()=>onCompleteAction?.Invoke());
        }

        private void Ram()
        {
            horizontalMovement.MovementSpeed = ramSpeed;
        }
    }
}