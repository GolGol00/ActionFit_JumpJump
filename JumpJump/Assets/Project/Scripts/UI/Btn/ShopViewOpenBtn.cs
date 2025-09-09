using UnityEngine;
using UnityEngine.EventSystems;
using UserInterface.UIModule.Components;

public class ShopViewOpenBtn : EventBtn
{
    public override async void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);
        SkinShopView view = await UINavigation.Instance.GetView<SkinShopView>();
        view?.ShowAsync();
    }
}
