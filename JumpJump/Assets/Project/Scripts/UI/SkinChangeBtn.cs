using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UserInterface.UIModule.Components;

public class SkinChangeBtn : EventBtn
{
    
    
    
    [SerializeField] private GameObject UnSelectCardImage;
    [SerializeField] private GameObject dimGameObject;
    
    
    [SerializeField] private SkinName _skinName;
    [SerializeField] private bool _isPurchase =false;
    [SerializeField] private bool _isSelect =false;

    private SkinShopView _parent;
    
    
    
    private void Start()
    {
        _parent = GetComponentInParent<SkinShopView>();
        ActivePanel().Forget();

    }


    public override void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);

        if (!_isPurchase)
        {
            // 인앱 결제창 띄우기
            return;
        }

        if (_isSelect) return;

        // 선택 처리
        _parent.UpdateSelectedSkin(this);

        ApplySkin().Forget();
        Debug.Log("클릭클릭클릭클릭클릭클릭클릭클릭클릭클릭클릭");
        
    }
    public async UniTask ApplySkin()
    {
        var player = JJGameManager.Instance.GetPlayer().GetComponent<JJPlayerController>();
        await player.SetSkin(_skinName);
    }

    public async UniTask ActivePanel()
    {
        if (_isPurchase)
        {
            UnSelectCardImage.SetActive(!_isSelect);
            dimGameObject.SetActive(false);
        }
        else
        {
            UnSelectCardImage.SetActive(true);
            dimGameObject.SetActive(true);
        }
    }
    public void SetSelect(bool isSelected)
    {
        _isSelect = isSelected;
    }
}
