using System;
using Cysharp.Threading.Tasks;
using Scripts.Core.Data;
using UnityEngine;

public class TutorialViewModel : ViewModelBase
{
    private TalkInteractionConfig _config;
    public int _currentIndex = 0;

    public Action<string> OnRequestExternalAction;

  
    public async UniTask OnNextClickedAsync()
    {
        await HandlePostDialogueActionAsync(_currentIndex);
    }
    
    private async UniTask HandlePostDialogueActionAsync(int index)
    {
      
        var playercontroller = JJGameManager.Instance.GetPlayer().GetComponent<JJPlayerController>();
        
        var tutorialView = UINavigation.Instance.GetExistView<TutorialView>();
        switch (index)
        {
            case 0:
                if (tutorialView != null)
                {
                    HUD.Instance.ActivateHud();        
                    playercontroller.SetInputLock(false);
                    await tutorialView.CloseAsync();
                }
                break;

            case 1:
              
                var token = playercontroller.GetCancellationTokenOnDestroy().Token;               
                playercontroller.SetInputLock(false);

                JJGameManager.Instance._isNewBee = false;
                DB.Play.IsNewBee = false;
                await playercontroller.HandleJumpReleasedAsync(false, token, true);
         
                if (tutorialView != null)
                {
                    HUD.Instance.ActivateHud();
                    await tutorialView.CloseAsync();
                }
                
              
                break;

            case 2:
                
                playercontroller.SetInputLock(false);
                if (tutorialView != null)
                {
                    HUD.Instance.ActivateHud();
                    await tutorialView.CloseAsync();
                }
                break;

            case 3:
                break;

            default:
                break;
        }
    }

    public override void Initialize()
    {
    }

    public override void CleanUp()
    {
        OnRequestExternalAction = null;
    }
}