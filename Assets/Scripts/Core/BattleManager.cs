using Core.Skill;
using Tools;
using UnityEngine;

namespace Core
{
    public class BattleManager : MonoBehaviour
    {
        private WorldManager worldManager;
        private SkillManager skillManager;
        private AfxManager afxManager;

        private void Start()
        {
            afxManager = new AfxManager();
            worldManager = new WorldManager();
            skillManager = new SkillManager();

            afxManager.Init();
        }

        public void CreateCharacter()
        {
            
        }
    }
}