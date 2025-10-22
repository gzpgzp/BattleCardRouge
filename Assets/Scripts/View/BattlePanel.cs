using System;
using System.Collections;
using System.Collections.Generic;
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

    public class BattlePanel : MonoBehaviour, MMEventListener<PlayerHealthEvent>
    {
        [SerializeField] private MMProgressBar healthBar;

        private float healthPoint;
        private float healthPercent;

        public void Awake()
        {
            this.MMEventStartListening<PlayerHealthEvent>();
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
    }
}