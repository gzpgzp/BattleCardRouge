using System;
using System.Collections.Generic;
using ResourceManger;
using Tools;
using UnityEngine;

namespace Core.CardCore.View
{
    public class CardPanelView : MonoBehaviour
    {
        [SerializeField] private RectTransform rect;
        [SerializeField] private List<CardContainerView> cardContainerViews = new List<CardContainerView>();

        public void AddCardContainer(CardContainer cardContainer)
        {
            var cardContainerView = ResourcesManager.Instance.LoadAndInstantiate("Prefabs/View/Cards/CardContainer",rect).GetComponent<CardContainerView>();
            cardContainerView.Init(cardContainer);
        }
    }
}