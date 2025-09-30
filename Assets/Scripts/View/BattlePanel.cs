using System;
using System.Collections;
using System.Collections.Generic;
using Core.CardCore;
using Core.CardCore.View;
using MoreMountains.Tools;
using UnityEngine;

namespace View
{
    public struct PlayerHealthEvent
    {
        public int health;
        public float healthPercent;
        public bool isInit;
        
        static PlayerHealthEvent e;

        public static void Trigger(int health, float healthPercent,bool isInit)
        {
            e.health = health;
            e.healthPercent = healthPercent;
            e.isInit = isInit;
            MMEventManager.TriggerEvent(e);
        }
    }
    
    public struct AddCardContainerEvent
    {
        public List<CardContainer> cardContainer;
        
        static AddCardContainerEvent e;

        public static void Trigger(List<CardContainer> cardContainer)
        {
            e.cardContainer = cardContainer;
            MMEventManager.TriggerEvent(e);
        }
    }


    public class BattlePanel : MonoBehaviour, MMEventListener<PlayerHealthEvent>, MMEventListener<AddCardContainerEvent>
    {
        [SerializeField] private CardPanelView cardPanelView;
        [SerializeField] private MMProgressBar healthBar;

        private float healthPoint;
        private float healthPercent;

        public void Awake()
        {
            this.MMEventStartListening<PlayerHealthEvent>();
            this.MMEventStartListening<AddCardContainerEvent>();
        }

        public void OnMMEvent(PlayerHealthEvent e)
        {
            if (e.isInit)
            {
                healthBar.SetBar(e.health,0,e.health);
            }
            else
            {
                healthBar.UpdateBar01(e.healthPercent);
            }

            healthPoint = e.health;
            healthPercent = e.healthPercent;
        }

        public void OnMMEvent(AddCardContainerEvent e)
        {
            foreach (var cardContainer in e.cardContainer)
            {
                cardPanelView.AddCardContainer(cardContainer);
            }
        }
    }
}