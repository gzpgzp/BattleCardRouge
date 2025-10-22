using DigitalRuby.Pooling;
using ResourceManger;
using Tools;
using UnityEngine;

namespace Tools
{
    public class GameObjectPool : Singleton<GameObjectPool>
    {
        public void Load(string objectPath)
        {
            var obj = ResourcesManager.Instance.Load<GameObject>(objectPath);
            SpawningPool.AddPrefab(obj.name, obj);
        }

        public void Load(string objectPath, string name)
        {
            var obj = ResourcesManager.Instance.Load<GameObject>(objectPath);
            SpawningPool.AddPrefab(name, obj);
        }

        public void Load(GameObject obj, string name)
        {
            SpawningPool.AddPrefab(name, obj);
        }

        public GameObject CreateGameObject(string objectName)
        {
            if (!SpawningPool.ContainsPrefab(objectName))
            {
                return null;
            }
            
            return SpawningPool.CreateFromCache(objectName);
        }

        public void RemoveGameObject(GameObject obj)
        {
            SpawningPool.ReturnToCache(obj);
        }

        public void ClearAll()
        {
            SpawningPool.RemoveAllPrefabs();
        }

    }
}