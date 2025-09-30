using System;
using System.Collections.Generic;

namespace Core.CardCore
{
    [Serializable]
    public class CardContext
    {
        public int cardId { get; set; }
        public string cardName { get; set; }
        public List<int> cardSkills { get; set; }
    }
}