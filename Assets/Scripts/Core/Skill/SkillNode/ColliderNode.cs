using System;
using Core.Agent;
using Tools;
using UnityEngine;

namespace Core.Skill.SkillNode
{
    public class ColliderNode : SkillNode
    {
        private Action<Transform, Collider2D> onTriggerEnterAction;
        
        public void InitBoxColl(int width, int height,Action<Transform,Collider2D> onTriggerEnterAction)
        {
            this.onTriggerEnterAction = onTriggerEnterAction;

            var box = gameObject.GetOrAddComponent<BoxCollider2D>();
            box.size = new Vector2(width, height);
            box.isTrigger = true;
            
            var rb = gameObject.GetOrAddComponent<Rigidbody2D>();
            rb.isKinematic = true;
            rb.gravityScale = 0;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (gameObject.activeSelf)
            {
                onTriggerEnterAction?.Invoke(transform, other);
            }
        }
    }
}