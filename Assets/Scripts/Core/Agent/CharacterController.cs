using System;
using System.Collections.Generic;
using System.Linq;
using Core.Skill;
using UnityEngine;
using MoreMountains.CorgiEngine;

namespace Core.Agent
{
    public enum Camp
    {
        None = 0,
        Player = 1,
        Enemy = 2,
        All = ~0,
    }

    public static class CampFilter
    {
        public static Camp GetCamps(List<Camp> camps)
        {
            var temp = Camp.None;
            foreach (var camp in camps)
            {
                temp |= camp;
            }

            return temp;
        }
        
        public static List<T> FilterByCampMask<T>(
            this IEnumerable<T> source,
            Func<T, Camp> campSelector,
            Camp selectedMask)
        {
            return source.Where(x => (campSelector(x) & selectedMask) != 0).ToList();
        }
    }


    public class CharacterController : MonoBehaviour
    {
        [SerializeField] private Character character;
        [SerializeField] private Camp camp;
        [SerializeField] private List<Camp> friendCamp;
        [SerializeField] private List<Camp> enemyCamp;

        public Character MyCharacter => character;
        
        public Camp MyCamp => camp;
        public Camp FriendCamp => CampFilter.GetCamps(friendCamp);
        public Camp EnemyCamp => CampFilter.GetCamps(enemyCamp);

        public void InitCharacterController(CharacterContext characterContext)
        {
            character = GetComponent<Character>();
            camp = characterContext.camp;
        }
    }
}