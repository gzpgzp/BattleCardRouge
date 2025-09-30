using System;
using DG.Tweening;
using Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using CameraType = Tools.CameraType;

namespace Core.CardCore.View
{
    public class CardMoveComponent : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IBeginDragHandler,
        IDragHandler,
        IPointerDownHandler,
        IPointerUpHandler
    {
        [SerializeField] private Text cardName;
        [SerializeField] private Text cardDescribe;
        [SerializeField] private Image cardImg;
        [SerializeField] private CanvasGroup canvasGroup;

        //UI移动相关
        [SerializeField] private RectTransform cardRect;
        private RectTransform cardParentTr;
        private RectTransform cardParent;
        private RectTransform topCardTr;

        //卡牌移动
        private Vector3 originPos;
        private Vector2 enterOffset;
        private bool isDrag;

        public bool IsDrag
        {
            get => isDrag;
        }

        private float cardHalfHeight;
        private float actionOffset;
        private Action shuffleAction;

        public void InitTransform(RectTransform cardParent, RectTransform topCardTr, RectTransform desk,
            Action shuffleAction)
        {
            transform.SetParent(cardParent);
            this.shuffleAction = shuffleAction;
            this.cardParent = cardParent;
            this.topCardTr = topCardTr;
            cardParentTr = cardParent;
            cardHalfHeight = cardRect.sizeDelta.y / 2;

            originPos = GetCardPosInScreen(cardRect.anchoredPosition);
            cardRect.position = desk.transform.position;
        }

        private Vector3 GetCardPosInScreen(Vector3 cardPos)
        {
            var cardScreenPos = CameraManager.Instance.GetCamera(CameraType.UI)
                .ScreenToWorldPoint(new Vector3(cardPos.x + Screen.width / 2, cardPos.y));
            cardScreenPos.z = 0;
            return cardScreenPos;
        }

        #region UI移动

        public void SetAnchoredPos(Vector3 pos)
        {
            originPos = GetCardPosInScreen(pos);

            cardRect.DOKill();
            cardRect.DOScale(Vector3.one, 0.3f);
            cardRect.DOMove(originPos, 0.3f);
        }

        private void Enter()
        {
            if (isDrag) return;
            cardRect.DOKill();
            cardRect.DOScale(Vector3.one * 1.5f, 0.3f);
            cardRect.DOMove(originPos, 0.3f);
            transform.SetParent(topCardTr);
        }

        private void Exit()
        {
            if (isDrag) return;
            cardRect.DOKill();
            cardRect.DOScale(Vector3.one, 0.3f);
            cardRect.DOMove(originPos, 0.3f);
            transform.SetParent(cardParent);
        }

        private void Release()
        {
            canvasGroup.blocksRaycasts = false;
            
            cardParent = cardParentTr;
            shuffleAction?.Invoke();
            Exit();
            
            canvasGroup.blocksRaycasts = true;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Enter();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Exit();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isDrag = true;
            cardRect.DOKill();
            cardRect.DOScale(Vector3.one * 1.5f, 0.1f);

            enterOffset = cardRect.anchoredPosition - eventData.position;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isDrag = false;
            Release();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            shuffleAction?.Invoke();
            isDrag = true;
        }

        public void OnDrag(PointerEventData eventData)
        {
            cardRect.anchoredPosition = eventData.position + enterOffset;
        }

        #endregion
    }
}