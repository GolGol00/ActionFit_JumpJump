using System.Collections.Generic;
using Scripts.Core.Data.Entities;
using UnityEngine;

namespace Scripts.UIModule.Provider
{
    public class ProviderPool : MonoBehaviour
    {
        [SerializeField] private int preloadPoolCount = 20;
        [SerializeField] private int maxPoolSize = 20;
        [SerializeField] private ProvideItem provideItemPrefab;
        [SerializeField] private Sprite[] provideItemSprites;
        public static ProviderPool Instance { get; private set; }
        private readonly Queue<ProvideItem> _availableObjects = new();
        private readonly HashSet<ProvideItem> _activeObjects = new();
        private int _currentPoolSize;

        private Dictionary<CurrencyType, Sprite> _mappingSprites;
        public void Awake()
        {
            Instance = this;
            MappingSprite();
            PrepareItem();
        }
        
        private void MappingSprite()
        {
            _mappingSprites = new Dictionary<CurrencyType, Sprite>
            {
                [CurrencyType.Gold] = provideItemSprites[0],
                [CurrencyType.Hammer] = provideItemSprites[1],
                [CurrencyType.Shaker] = provideItemSprites[2],
                [CurrencyType.None] = null,
            };
        }

        private void PrepareItem()
        {
            for (int i = 0; i < preloadPoolCount; i++) CreateProvideItem();
        }

        private void CreateProvideItem()
        {
            if (provideItemPrefab == null) return;
            ProvideItem provideItem = Instantiate(provideItemPrefab, transform);
            provideItem.InitItem();
            _availableObjects.Enqueue(provideItem);
            _currentPoolSize++;
        }

        public ProvideItem GetFromPool(CurrencyType currencyType)
        {
            ProvideItem provideItem;
            if (_availableObjects.Count > 0) provideItem = _availableObjects.Dequeue();
            else if (_currentPoolSize < maxPoolSize)
            {
                ExpandPool(1);
                provideItem = _availableObjects.Dequeue();
            }
            else return null;
            if (provideItem == null) return null;
            provideItem.SetImage(currencyType, _mappingSprites[currencyType]);
            _activeObjects.Add(provideItem);
            return provideItem;
        }

        public void ReturnPool(ProvideItem provideItem)
        {
            if (provideItem == null) return;
            if (!_activeObjects.Contains(provideItem)) return;
            _activeObjects.Remove(provideItem);
            provideItem.InitItem();
            _availableObjects.Enqueue(provideItem);
        }

        private void ExpandPool(int additionalSize)
        {
            int newSize = Mathf.Min(_currentPoolSize + additionalSize, maxPoolSize);
            int objectsToCreate = newSize - _currentPoolSize;
            for (int i = 0; i < objectsToCreate; i++) CreateProvideItem();
        }
    }
}