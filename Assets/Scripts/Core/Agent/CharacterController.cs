using Core.Skill;
using UnityEngine;
using MoreMountains.CorgiEngine;

namespace Core.Agent
{
    public class CharacterController : MonoBehaviour
    {
        [SerializeField] private Character character;
        [SerializeField] private Camp camp;

        public void InitCharacterController(CharacterContext characterContext)
        {
            character = GetComponent<Character>();
            camp = characterContext.camp;
        }

        public Camp GetCamp()
        {
            return camp;
        }
    }
}