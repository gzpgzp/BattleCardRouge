using ResourceManger;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Core.CardCore.View
{
    public class CardView: MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private Text nameTxt;
        [SerializeField] private Text descriptionTxt;
        
        public void Init(CardBase card)
        {
            nameTxt.text = card.CardContext.cardName;
            descriptionTxt.text = card.GetDescription();
            image.sprite = ResourcesManager.Instance.Load<Sprite>(ImagePath.MissileCard);
        }
    }
}