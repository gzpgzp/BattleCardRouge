using System;
using Tools;
using UnityEngine;

namespace Core.Agent.Weapon
{
    public class WeaponFx : MonoBehaviour
    {
        [SerializeField] protected GameObject attackFxPrefab;
        [SerializeField] protected GameObject underAttackFxPrefab;

        private string attackFxName;
        private string underAttackFxName;
        
        public void Start()
        {
            attackFxName = attackFxPrefab.name;
            underAttackFxName = underAttackFxPrefab.name;
            
            GameObjectPool.Instance.Load(attackFxPrefab,attackFxName);
            GameObjectPool.Instance.Load(underAttackFxPrefab,underAttackFxName);
        }

        public void OnUse()
        {
            var obj = GameObjectPool.Instance.CreateGameObject(attackFxName);
            obj.transform.localPosition = Vector3.zero;
        }

        public void OnHit()
        {
            var obj = GameObjectPool.Instance.CreateGameObject(underAttackFxName);
            obj.transform.localPosition = Vector3.zero;
        }
    }
}