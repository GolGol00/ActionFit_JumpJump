using System.Collections.Generic;
using Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

public enum HUDParts
{
    Score = 0,
    Option,
    Restart,
    Leaderboard,
}

[System.Serializable]
public class HUDPartPair
{
    public HUDParts part;
    public GameObject obj;
}
public class HUD : MonoBehaviour
{
    public static HUD Instance { get; private set;}

    
    [SerializeField] private List<HUDPartPair> _hudPartList = new List<HUDPartPair>();

    private Dictionary<HUDParts, GameObject> _hudCompos = new();
    
    private void Awake()
    {
        Instance = this;
        foreach (var pair in _hudPartList)
        {
            if (!_hudCompos.ContainsKey(pair.part))
            {
                
                _hudCompos.Add(pair.part, pair.obj);
            }
        }

        InActivateHud();
        
    }

    public void ActivateHud()
    {
         InActivateHud();

         if (JJGameManager.Instance.GetGameState() == GameState.Lobby)
         {
             ActivateCertainHUD(HUDParts.Option).Forget();
             return;
         }
         
         foreach (var kvp in _hudCompos)
         {
             if (kvp.Value != null&& kvp.Key != HUDParts.Leaderboard) kvp.Value.SetActive(true);
         }

         TimeController.ResumeAllUpdates();
    }
    public void InActivateHud()
    {
        foreach (var kvp in _hudCompos)
        {
            if (kvp.Value != null) kvp.Value.SetActive(false);
        }
    }

    public async void Restart()
    {
        var gameOverView = await  UINavigation.Instance.SafeGetView<GameOverView>();
        gameOverView.Restart(true);
    }

    public async UniTask ActivateCertainHUD(HUDParts hudName)
    {
        if (_hudCompos.ContainsKey(hudName))
        {
            if (hudName ==HUDParts.Score)
            {
                var scoreView = UINavigation.Instance.GetExistView<ScoreView>();
                await scoreView.ShowAsync();
            }
            _hudCompos[hudName].SetActive(true);
        }
    }
    public void InActivateCertainHUD(HUDParts hudName)
    {
        if (_hudCompos.ContainsKey(hudName))
        {
            
            _hudCompos[hudName].SetActive(false);
        }
    }
    
    public GameObject GetHudPart(HUDParts hudName) => _hudCompos[hudName];
    
}
