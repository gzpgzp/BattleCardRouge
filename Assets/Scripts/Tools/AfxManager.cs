using DG.Tweening;
using UnityEngine;

namespace Tools
{
    public class AfxManager : Singleton<AfxManager>
    {
        private const string Explosion = "Prefabs/Skills/Explosion";
        private const string GetItemAfx = "Prefabs/PickUpItem/BalloonPopExplosion";

        private const string BloodExplosion = "Prefabs/Entity/BloodExplosion2D";
        
        private const string Missile = "Prefabs/Skills/Skill_1_Missile";
        
        public void Init()
        {
            GameObjectPool.Instance.Load(Explosion,"Explosion");
            GameObjectPool.Instance.Load(Missile,"Missile");
            GameObjectPool.Instance.Load(GetItemAfx,"GetItemAfx");
            GameObjectPool.Instance.Load(BloodExplosion, AfxName.BloodExplosion);
        }

        public GameObject GetAfx(string prefabName)
        {
            var obj =  GameObjectPool.Instance.CreateGameObject(prefabName);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            return obj;
        }

        public void RemoveAfx(GameObject obj)
        {
            obj.transform.DOKill();
            GameObjectPool.Instance.RemoveGameObject(obj);
        }
    }
}