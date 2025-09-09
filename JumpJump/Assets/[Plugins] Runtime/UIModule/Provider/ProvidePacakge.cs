using System;
using Scripts.Core.Data.Entities;
using Scripts.Core.IAP;

namespace Scripts.UIModule.Provider
{
    [Serializable]
    public struct ProvidePackage
    {
        public ProductType productType;
        public ProvideValue[] provideValues;
    }
    
    [Serializable]
    public struct ProvideValue
    {
        public CurrencyType currencyType;
        public long provideValue;
    }
}