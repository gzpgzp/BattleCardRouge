using MoreMountains.CorgiEngine;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;

namespace Core.Agent.Weapon
{
    public class RecoilMeleeWeapon : MeleeWeapon
    {
        [MMInspectorGroup("Feedbacks", true, 33)]
        public MMFeedbacks weaponRecoilFeedback;
        
        [MMInspectorGroup("Melee Recoil", true, 80)]
        
        [Tooltip("melee weapon character recoil")]
        public Vector2 recoilDirection;

        public override void WeaponHit()
        {
            base.WeaponHit();
            
        }
    }
}