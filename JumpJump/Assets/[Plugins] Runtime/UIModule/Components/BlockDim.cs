using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UserInterface.UIModule.Components
{
    [RequireComponent(typeof(Image))]
    public class BlockDim : MonoBehaviour, IPointerClickHandler
    {
        [Header("Dim Shape Settings")]
        [SerializeField] private Color dimColor = new(0, 0, 0, 0.9f);
        
        private Image _dimImage;
        private Action _onDimClick;
        private bool _isClosable;
        private RectTransform _rectTransform;
        private readonly Stack<UIView> _dimStack = new();
        private bool _isInit;
        private TMP_Text _closeDesc;
        
        private void Initialized()
        {
            if(_isInit) return;
            _rectTransform = GetComponent<RectTransform>();
            _dimImage = GetComponent<Image>();
            _closeDesc = GetComponentInChildren<TMP_Text>();
            _dimImage.color = dimColor;
            _dimImage.raycastTarget = true;
            _isInit = true;
        }
    
        public void SetDimClickCallback(bool isClosable, Action callback)
        {
            _isClosable = isClosable;
            _onDimClick = callback;
        }
    
        public void Show(UIView uiView)
        {
            Initialized();
            gameObject.SetActive(true);
            _closeDesc?.gameObject.SetActive(_isClosable);
            if (_dimStack.Contains(uiView)) RemoveUIFromStack(uiView);
            _dimStack.Push(uiView);
            int index = uiView.GetComponent<RectTransform>().GetSiblingIndex();
            if(index == 0) _rectTransform.SetAsFirstSibling();
            else _rectTransform.SetSiblingIndex(index - 1);
        }
    
        public void Hide()
        {
            if(gameObject==null) return;
            gameObject.SetActive(false);
        }
        
        public void HandleUIClose(UIView closingView)
        {
            if (_dimStack.Count <= 0) return;
            if (_dimStack.Peek() != closingView)
            {
                if (!_dimStack.Contains(closingView)) return;
                RemoveUIFromStack(closingView);
                return;
            }
            _dimStack.Pop();
            
            if (_dimStack.Count > 0)
            {
                UIView previousView = _dimStack.Peek();
                int index = previousView.GetComponent<RectTransform>().GetSiblingIndex();
                _rectTransform.SetSiblingIndex(index - 1);
            }
            else
            {
                Hide();
                _rectTransform.SetAsFirstSibling();
            }
        }
        
        private void RemoveUIFromStack(UIView uiView)
        {
            Stack<UIView> tempStack = new Stack<UIView>();
            while (_dimStack.Count > 0)
            {
                UIView current = _dimStack.Pop();
                if (current != uiView) tempStack.Push(current);
                else break;
            }
            
            while (tempStack.Count > 0)  _dimStack.Push(tempStack.Pop());
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_isClosable) _onDimClick?.Invoke();
        }
    }
}