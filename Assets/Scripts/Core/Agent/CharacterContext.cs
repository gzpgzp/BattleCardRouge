using System;
using System.Collections.Generic;
using Core.CardCore;
using Core.Skill;

namespace Core.Agent
{
    [Serializable]
    public class CharacterContext
    {
        public int characterId;
        public float speed { get; set; }
        public int maxJumpCount { get; set; }
        public float jumpForce { get; set; }
        public float dashForce { get; set; }
        public float dashDuration { get; set; }
        public float dashCoolDown { get; set; }
        public float dashSpeed { get; set; }
        public float attackForce { get; set; }
        public int health { get; set; }
        public Camp camp { get; set; }
    }

    [Serializable]
    public class PlayerCharacterContext
    {
        public List<CardTriggerType> cardTriggerTypes { get; set; }
    }
}