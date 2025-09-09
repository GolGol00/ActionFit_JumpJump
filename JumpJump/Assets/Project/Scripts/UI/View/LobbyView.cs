using UnityEngine;
using UnityEngine.EventSystems;

public class LobbyView : UI<LobbyViewModel>
{
    protected override void BindViewModel()
    {
     
    }
    
    public async void PlayGame()
    {
        JJGameManager.Instance.SetGameState(GameState.InGame);
        JJGameManager.Instance.ReStartGame();
        JJGameManager.Instance.GetPlayer().GetComponent<JJPlayerController>().Getrigid().useGravity = true;
    }
}
