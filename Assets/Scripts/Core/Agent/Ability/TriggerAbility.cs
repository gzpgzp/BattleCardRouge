using System;
using Core.CardCore;
using MoreMountains.CorgiEngine;
using UnityEngine;

namespace Core.Agent.Ability
{
    public class TriggerAbility : CharacterAbility
    {
        [SerializeField] private CardTriggerType cardTriggerType;
    }
}