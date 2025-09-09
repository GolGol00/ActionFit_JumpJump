using System;
using DG.Tweening;
using Scripts.Core.Data.Entities;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.UIModule.Provider
{
    public class ProvideItem : MonoBehaviour
    {
        private Image _image;
        private CurrencyType _currencyType;
        public void InitItem()
        {
            _image ??= GetComponent<Image>();
            _image.sprite = null;
            gameObject.SetActive(false);
            transform.localPosition = Vector3.zero;
        }

        public void SetImage(CurrencyType type, Sprite sprite)
        {
            _currencyType = type;
            _image.sprite = sprite;
            gameObject.SetActive(true);
        }

        public void Move(Transform startTransform, Transform endTransform, float speed)
        {
            transform.position = startTransform.position;
            var punchScale = transform.localScale * 0.8f;
            transform.DOKill(true);
            transform.DOMove(endTransform.position, speed).SetEase(Ease.InOutQuad).OnComplete(()=>
            {
                endTransform.DOKill(true);
                endTransform.DOPunchScale(punchScale, 0.1f, 1).SetEase(Ease.InBounce).OnComplete(() =>
                {
                    ItemProvider.OnChangeValue?.Invoke(_currencyType);
                    ProviderPool.Instance.ReturnPool(this);
                });
            });
        }
    }
}