using UnityEngine;
using UnityEngine.EventSystems;
using UserInterface.UIModule.Components;

public class OpenOptionViewBtn : EventBtn
{
    public override async void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);
        HUD.Instance.InActivateHud();
        OptionView view = await UINavigation.Instance.GetView<OptionView>();
        view?.ShowAsync();
    }
}
