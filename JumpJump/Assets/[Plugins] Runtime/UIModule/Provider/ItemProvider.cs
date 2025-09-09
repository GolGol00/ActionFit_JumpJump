using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Scripts.Core.Data;
using Scripts.Core.Data.Entities;
using Scripts.UIModule.ChangeValue;
using UnityEngine;

namespace Scripts.UIModule.Provider
{
    public class ItemProvider : MonoBehaviour
    {
        [SerializeField] protected bool useOverridingSorting;
        //[SerializeField] private bool isOverlay = true;
        [SerializeField] private CurrencyType currencyType;
        [SerializeField] private ChangePropObject changePropObject;
        [SerializeField] private Transform itemTransform;
        [SerializeField] private float provideDuration = 1f;
        public static Action<CurrencyType, Transform> OnProvide;
        public static Action<CurrencyType> OnChangeValue;
        public static Action<bool> OverridingSortAction;
        private Canvas _canvas;
        
        private void Awake()
        {
            if (TryGetComponent(out _canvas))
            {
                _canvas.overrideSorting = false;
            }
        }
        
        private void OnEnable()
        {
            OnChangeValue += UpdateValue;
            OnProvide += ChangeValue;
            if (useOverridingSorting) OverridingSortAction += OverridingSort;
        }

        private void OnDisable()
        {
            OnChangeValue -= UpdateValue;
            OnProvide -= ChangeValue;
            if (useOverridingSorting) OverridingSortAction -= OverridingSort;
        }
        
        

        private void ChangeValue(CurrencyType type, Transform startTransform)
        {
            if (currencyType != type) return;
            SendingItem(type, startTransform);
        }

        private async void SendingItem(CurrencyType type, Transform startTransform)
        {
            for (int i = 0; i < 10; i++)
            {
                ProvideItem item = ProviderPool.Instance.GetFromPool(type);
                item.Move(startTransform, itemTransform, provideDuration);
                await UniTask.Delay(100);
            }
        }

        private void UpdateValue(CurrencyType type)
        {
            long currency = DB.Currency.GetValue(type);
            changePropObject.UpdateValue(currency);
        }
        
        private void OverridingSort(bool sorting)
        {
            _canvas.overrideSorting = sorting;
        }
    }
}