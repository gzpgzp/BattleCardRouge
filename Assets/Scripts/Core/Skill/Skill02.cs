using Core.Agent;
using Core.Skill.SkillNode;
using DG.Tweening;
using ResourceManger;
using Tools;
using UnityEngine;

namespace Core.Skill
{
    public class Skill02 : SkillBase
    {
        private int missileDamage = 10;
        private Vector2 explosionRange = Vector2.one * 2;
        private float hurtForce = 5f;

        public override void OnEquip()
        {
        }

        public override void OnUnEquip()
        {
        }

        public override void OnTrigger()
        {
            var missile = AfxManager.Instance.GetAfx("Missile");
            missile.transform.rotation = Quaternion.Euler(0, 0, 90);
            var startPos = owner.transform.position;

            missile.transform.position = startPos;
            var targetPos = missile.transform.position.y - 10;
            missile.transform.DOLocalMoveY(targetPos, 0.5f).SetEase(Ease.Linear).OnComplete(() =>
            {
                OnMissileCollision(missile.transform, null);
            }); // todo: 将时间改为速度计算出来的

            var colliderNode = missile.AddComponent<ColliderNode>();
            colliderNode.InitBoxColl(2, 1, OnMissileCollision);
        }

        private void OnMissileCollision(Transform missile, Collider2D other)
        {
            BaseCharacter character = null;
            if (other != null)
            {
                character = other.GetComponent<BaseCharacter>();
            }

            if (other == null || (other.gameObject.CompareTag(GameObjectTag.CollisionableTag) &&
                                  (character == null || character != owner)))
            {
                var explosion = AfxManager.Instance.GetAfx("Explosion");
                explosion.transform.position = missile.position;
                AfxManager.Instance.RemoveAfx(missile.gameObject);
             
                var enemies = SkillManager.Instance.GetCharacterInBoxRange(missile.position, explosionRange,Camp.Enemy);
                foreach (var enemy in enemies)
                {
                    WorldManager.Instance.DoDamage(owner, enemy, missileDamage);
                }
                
                var allCharacter = SkillManager.Instance.GetCharacterInBoxRange(missile.position, explosionRange);
                foreach (var c in allCharacter)
                {
                    var dir = (c.transform.position - explosion.transform.position).normalized * hurtForce;
                    WorldManager.Instance.DoForce(owner, c, dir);
                }
            }
        }
    }
}