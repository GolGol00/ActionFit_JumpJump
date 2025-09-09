

using System;
using Core;
using Cysharp.Threading.Tasks;
using UnityEngine;
using DG.Tweening;
using JSAM;
using ProjectCore.Monetize;
using ProjectCore.Preference;
using Scripts.Core.Data;
using Scripts.Core.Data.Define;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;


public enum GameState { Lobby, InGame }
public enum GameRestartType { Restart = 0, Resume }


public class JJGameManager : MonoBehaviour
{
    public static JJGameManager Instance { get; private set; }
    [SerializeField] private BlockSpawner _blockSpawner;
    public BlockSpawner GetBlockSpawner() => _blockSpawner;
    
    [SerializeField] private InGameCamController _inGameCamController;
    public InGameCamController GetCameraController() {return _inGameCamController;}
    [SerializeField] private GameObject _player;
    public GameObject GetPlayer(){return _player;}
    [SerializeField] private EffectManager effectManager;
    public EffectManager GetEffectManager(){return effectManager;}
    private GameState _gameState = GameState.Lobby;
    public GameState GetGameState(){return _gameState;}
    public void SetGameState(GameState state){_gameState = state;}
    
    [Header("SaveData")] 
    [SerializeField]
    private int _score = 0;

    [SerializeField] 
    private float _playTime = 0;
    
    public float GetPlayTime(){return _playTime;}
    public void SetPlayTime(float value){ _playTime = value; }

    public void AddPlayTime(float value)
    {
        _playTime += value; 
        
    }

    public bool _isNewBee = true;
    
    
    
    public int GetScore() => _score;
    public void SetScore(int score) => _score = score;
    public void AddScore(int score) => _score += score;

    
    [SerializeField]
    private GameObject _titleFake;
    
    
    private string _lastSentScoreEvent;
    
    
    public GameRestartType _curRestartType = GameRestartType.Restart;
    
    public bool BootReady { get; private set; }
    private UniTaskCompletionSource<bool> _bootReadyTcs = new();
    public UniTask WaitBootReadyAsync() => _bootReadyTcs.Task;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        _titleFake.SetActive(true);
    }

    private async void Start()
    {
        _isNewBee = DB.Play.IsNewBee;
        BootReady = true;
        _bootReadyTcs.TrySetResult(true);
        _player.GetComponent<JJPlayerController>().Getrigid().useGravity = false;
        //await PreloadAllUIViewsAsync();
        var lobby = await UINavigation.Instance.SafeGetView<LobbyView>();
        await lobby.ShowAsync();
        HUD.Instance.InActivateHud();
        await HUD.Instance.ActivateCertainHUD(HUDParts.Option);
        //await HUD.Instance.ActivateCertainHUD(HUDParts.Leaderboard);
        _titleFake.SetActive(false);
    }

    public async void ReStartGame()
    {
        
        Prefs.SaveAll();
        _curRestartType = GameRestartType.Restart;
        HUD.Instance.ActivateHud();
        _blockSpawner.DespawnAllActiveBlock();
        _blockSpawner.SpawnInitial();
        var scoreView = await UINavigation.Instance.SafeGetView<ScoreView>();
        scoreView.ViewModel.ResetScore();
        SetPlayTime(0);
        SetScore(0);
        SingularEventHelper.Reset();
            
        _player.GetComponent<JJPlayerController>().ReStartPlayer();
        TimeController.ResumeAllUpdates();

        // var overview = await UINavigation.Instance.GetView<GameOverView>();
        // overview.ToggleResumeBtn();
    }
    
    public  void ResumeGame()
    {
        _curRestartType = GameRestartType.Resume;
        HUD.Instance.ActivateHud();
        
        var current = _blockSpawner._currentBlock;
        if (current != null)
        {
            var blockBase = current.GetComponent<BlockBase>();
            blockBase?.RestoreOrigin();

            var col = current.GetComponent<Collider>();
            if (col) col.enabled = true;
        }
        
        _blockSpawner.RestoreCurrentBlock();

        _player.GetComponent<JJPlayerController>().ReStartPlayer();
        TimeController.ResumeAllUpdates();
    }
    
    private void OnApplicationQuit()
    {
        Prefs.Save(GameData.SaveDataName);
    }
    
    public void ToggleEffect()
    {
        _player.GetComponent<JJPlayerController>()._isEffectOn =
            ! _player.GetComponent<JJPlayerController>()._isEffectOn;
    }

    public async void OpenRatingView()
    {
        var rateview = await UINavigation.Instance.SafeGetView<RatingView>();       
        await rateview.ShowAsync();
    }
    
    public async UniTask SendScoreSingularEvent( )
    {
#if SDK_INSTALLED_SINGULAR
        int score = GetScore();
        foreach (var eName in SingularEventHelper.GetScoreAchievedEvents(score))
        {
            Singular.SingularSDK.Event(eName);
        }
#endif
    }

    
}
