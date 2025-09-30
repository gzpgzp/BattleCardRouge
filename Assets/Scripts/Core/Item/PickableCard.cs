using Core.CardCore;
using Core.Agent;
using Core.Agent.Ability;
using Tools;
using UnityEngine;

namespace Core.Item
{
    public class PickableCard : TriggerItem
    {
        private CardBase myCard;

        public void Init(CardBase card)
        {
            myCard = card;
        }

        public override void OnTriggerAction(Collider2D other)
        {
            var pickUp = other.gameObject.GetComponent<CharacterSkillContentAbility>();
            if (pickUp != null)
            {
                pickUp.OnGetCard(myCard);

                var obj = GameObjectPool.Instance.CreateGameObject("GetItemAfx");
                obj.transform.position = transform.position;
                Destroy(gameObject);
            }
        }
    }
}