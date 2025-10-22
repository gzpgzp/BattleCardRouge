using Tools;
using UnityEngine;
using UnityTimer;

namespace Core.Skill
{
    // 角色攻击
    public class Skill00 : SkillBase
    {
        private Transform attackTr;
        private float attackBoxWidth;
        private float attackBoxHeight;
        private Vector2 boxSize = Vector2.zero;
        private Vector2 boxOffset = Vector2.zero;
        private float attackJudgeTime = 0.1f;

        public override void OnEquip()
        {
        }

        public override void OnUnEquip()
        {
        }

        public override void Trigger()
        {
            var obj = GameObjectPool.Instance.CreateGameObject("boxColliderObj");
            var box = obj.GetComponent<BoxCollider2D>();
            boxSize.x = attackBoxWidth;
            boxSize.y = attackBoxHeight;
            box.size = boxSize;
            box.offset = boxOffset;
            obj.transform.SetParent(attackTr);
            obj.transform.localPosition = Vector3.zero;
            box.enabled = false;

            Timer.Register(attackJudgeTime, AttackJudge);
        }

        private void AttackJudge()
        {
            var characters = SkillManager.Instance.GetCharacterInBoxRange(attackTr.position, boxSize, owner.EnemyCamp);
            
        }
    }
}