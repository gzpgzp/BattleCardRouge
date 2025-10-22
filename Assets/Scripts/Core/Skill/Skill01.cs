using Core.Agent;
using Core.Agent.Ability;
using Core.Skill.SkillNode;
using DG.Tweening;
using ResourceManger;
using Tools;
using UnityEditor.VersionControl;
using UnityEngine;

namespace Core.Skill
{
    // 向前发射导弹
    public class Skill01 : SkillBase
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

        public override void Trigger()
        {
            var missile = AfxManager.Instance.GetAfx("Missile");
            var startPos = owner.transform.position;

            missile.transform.position = startPos;
            var targetPos = missile.transform.position.x + (owner.transform.localScale.x > 0 ? 1 : -1) * 10;
            missile.transform.DOLocalMoveX(targetPos, 0.5f).SetEase(Ease.Linear).OnComplete(() =>
            {
                OnMissileCollision(missile.transform, null);
            }); // todo: 将时间改为速度计算出来的

            var colliderNode = missile.AddComponent<ColliderNode>();
            colliderNode.InitBoxColl(2, 1, OnMissileCollision);
        }

        private void OnMissileCollision(Transform missile, Collider2D other)
        {
            CharacterSkillContentAbility character = null;
            if (other != null)
            {
                character = other.GetComponent<CharacterSkillContentAbility>();
            }

            if (other == null || (other.gameObject.CompareTag(GameObjectTag.CollisionableTag) &&
                                  (character == null || character != owner)))
            {
                var enemies = SkillManager.Instance.GetCharacterInBoxRange(missile.position, explosionRange,Camp.Enemy);
                var explosion = AfxManager.Instance.GetAfx("Explosion");
                explosion.transform.position = missile.position;

                AfxManager.Instance.RemoveAfx(missile.gameObject);

                foreach (var enemy in enemies)
                {
                    WorldManager.Instance.DoDamage(owner, enemy, missileDamage);
                    var dir = (enemy.transform.position - explosion.transform.position).normalized * hurtForce;
                    WorldManager.Instance.DoForce(owner, enemy, dir);
                }
            }
        }
    }
}