using UnityEngine;

public abstract partial class UIView
{
    [Header("Background Settings")]
    [SerializeField] private bool useDim = true;
    [SerializeField] private bool closeDimClick;

    private void SetUpBlockDim()
    {
        if (useDim)
        {
            UINavigation.Instance.Dim.SetDimClickCallback(closeDimClick, CloseAction);
            UINavigation.Instance.Dim.Show(this);
        }
        else UINavigation.Instance.Dim.Hide();
    }

    private async void CloseAction()
    {
        await CloseAnimationAsync();
    }
}