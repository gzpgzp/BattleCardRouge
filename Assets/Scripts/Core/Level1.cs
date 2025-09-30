using System;
using System.Collections.Generic;
using Core.CardCore;
using Core.Agent;
using Core.Agent.Ability;
using Core.Item;
using Core.Skill;
using ResourceManger;
using Tools;
using UnityEngine;
using CharacterController = Core.Agent.CharacterController;

namespace Core
{
    public class Level1 : MonoBehaviour
    {
        public void Start()
        {
            Init();
            CreatePlayer(1);
            CreateCards(new Vector2(2, 1));
            CreateCards(new Vector2(3, 1));
        }

        public void Init()
        {
            GameObjectPool.Instance.Load("Prefabs/PickUpItem/PickUpCard", "PickUpCard");
        }

        public void CreateCards(Vector2 pos)
        {
            var card = GameObjectPool.Instance.CreateGameObject("PickUpCard").GetComponent<PickableCard>();
            card.transform.position = pos;
            card.Init(CardFactory.Instance.CreateCard(1));
        }

        private GameObject CreateCharacter(int characterId)
        {
            var obj = ResourcesManager.Instance.LoadAndInstantiate($"{CharacterPath.PrefabPrePath}Character_{characterId}",transform); // todo: 使用对象池
            
            return obj;
        }

        private void CreatePlayer(int characterId)
        {
            var character = CreateCharacter(characterId);

            var controller = character.GetOrAddComponent<CharacterController>();
            controller.InitCharacterController(new CharacterContext()
            {
                camp = Camp.Player
            });
            
            var skillContent = character.GetOrAddComponent<CharacterSkillContentAbility>();
            skillContent.InitBattleCharacter(new SkillContentContext()
            {
                CardTriggers = new List<CardTriggerType>()
                    { CardTriggerType.Attack, CardTriggerType.Jump, CardTriggerType.Hurt, CardTriggerType.Kill }
            });
            
            
        }

        private void CreateEnemy(int enemyId)
        {
            var character = CreateCharacter(enemyId);
        }
    }
}