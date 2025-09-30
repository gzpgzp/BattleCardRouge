using System;
using UnityEngine;

namespace Core.Item
{
    public abstract class TriggerItem : MonoBehaviour
    {
        public abstract void OnTriggerAction(Collider2D other);

        public void OnTriggerEnter2D(Collider2D other)
        {
            OnTriggerAction(other);
        }
    }
}