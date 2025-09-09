using Core;
using UnityEngine;
using UserInterface.UIModule.Components;

namespace Scripts.UIModule.Components
{
    public enum CloseType
    {
        CurrentView,    // 현재 최상위 View 닫기
        ParentView,     // 부모 GameObject에서 UIView 찾아서 닫기
        TargetView,     // 지정된 특정 View 닫기
        AllViews,       // 모든 View 닫기
        BackToRoot      // 루트 View로 돌아가기
    }
    
    public class CloseBtn : EventBtn
    {
        [Header("닫기 설정")]
        [SerializeField] private CloseType closeType = CloseType.CurrentView;
        [SerializeField] private UIView targetView;

        protected override void OnEnable()
        {
            base.OnEnable();
            onClickEvent.AddListener(ExecuteCloseAction);
        }

        public async void ExecuteCloseAction()
        {
            UIView viewToClose = null;
            switch (closeType)
            {
                case CloseType.CurrentView:
                    viewToClose = UINavigation.Instance.GetTopView();
                    break;
                    
                case CloseType.ParentView:
                    viewToClose = GetComponentInParent<UIView>();
                    break;
                    
                case CloseType.TargetView:
                    viewToClose = targetView;
                    break;
                    
                case CloseType.AllViews:
                    await UINavigation.Instance.CloseAll();
                    return;
                    
                case CloseType.BackToRoot:
                    UINavigation.Instance.GoToRoot();
                    return;
            }
            
            if (viewToClose != null)
            {
                switch (viewToClose.OpenMode)
                {
                    case UIOpenPolicy.Single:
                        await UINavigation.Instance.HandleSingleViewClosed(viewToClose);
                        break;
                    case UIOpenPolicy.Stack:
                        await UINavigation.Instance.HandleStackViewClosed(viewToClose);
                        break;
                }
            }
            else
            {
                Debug.LogWarning($"[CloseBtn] 닫을 View를 찾을 수 없습니다. CloseType: {closeType}");
            }
        }
        
        public void SetTargetView(UIView view)
        {
            targetView = view;
            closeType = CloseType.TargetView;
        }
        
        public void SetCloseType(CloseType type)
        {
            closeType = type;
        }
    }
}