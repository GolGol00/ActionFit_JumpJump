
using System;
using Cysharp.Threading.Tasks;
using JSAM;
using ProjectCore.Module;
using ProjectCore.Monetize;
using ProjectCore.PlatformService;
using ProjectCore.Preference;
using Scripts.Core.Data;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using Project.Scripts.LeaderBoard;
using ProjectCore;
using Singular;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.U2D;


#if UNITY_EDITOR
using ProjectCore.Editor;
[CreateAssetMenu(fileName = "Coworkflow Workflow", menuName = GlobalAccess.CreateAssetMenuSOWorkflowPath + "Coworkflow")]
#endif
// Setup your workflow order(Sequence) here.
[Workflow(0)]
public class Coworkflow : ProjectWorkflowSO
{
    public static bool IsAuthenticated { get; private set; }
    public static LeaderBoardService LeaderBoardService { get; private set; }
    [SerializeField] private SpriteAtlas userAtlas;
    public override async UniTask<bool> FlowAsync()
    {
        Prefs.LoadAll();
        await UniTask.WaitUntil(() => Prefs.Initialized);
        await WaitFromSDK();
#if UNITY_ANDROID
        LoadGPGS();
#endif
        await SettingLanuage();
        await UniTask.WaitUntil(() => Haptic.Initialized);
        LoadDeviceSettings();

        Debug.Log("CoWorker Workflow Start");
        
        return true;
    }
    private async UniTask<bool> WaitFromSDK()
    {
        try
        {
            PlatformMax.Initialize();
            await UniTask.WaitUntil(() => PlatformMax.Initialized);
            PlatformSingular.Initialize();
            await UniTask.WaitUntil(() => PlatformSingular.Initialized);
            AppOpenSet().Forget();
            PlatformFirebase.Initialize();
            await UniTask.WaitUntil(() => PlatformFirebase.Initialized);
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"MainWorkflow, From SDK Initialize Failed: {exception.Message}");
            return false;
        }
    }

    private async UniTaskVoid AppOpenSet()
    {
        UniTask timeoutTask = UniTask.Delay(5000);
        UniTask adReadyTask = UniTask.WaitUntil(ADS.WrappingIsAppOpenAdAvailable);
        await UniTask.WhenAny(timeoutTask, adReadyTask);
        ADS.ShowAppOpen();
        ADS.EnableBanner(); 
    }
    
    
    private void LoadGPGS()
    {
        try
        {
            PlayGamesPlatform.Activate();
            PlayGamesPlatform.Instance.localUser.Authenticate
            ((success, message) =>
            {
                IsAuthenticated = success;
                DB.Play.LoginID = PlayGamesPlatform.Instance.GetUserId();
                if (userAtlas == null) throw new NullReferenceException("User Atlas is Null");
                LeaderBoardService ??= new LeaderBoardService(userAtlas);
                LeaderBoardService.SubmitScoreIfHigher();
                Debug.Log($"AUTH : GAMING SERVICES {message}");
            });
        }
        catch (Exception e)
        {
            LeaderBoardService ??= new LeaderBoardService(userAtlas);
            LeaderBoardService.SubmitScoreIfHigher();
        }
    }
    
    private async void LoadDeviceSettings()
    {
        Haptic.Initialize();
        await UniTask.WaitUntil(() => Haptic.Initialized);
        AudioManager.SoundMuted = DB.Setting.IsSoundMute;
        AudioManager.MusicMuted = DB.Setting.IsMusicMute;
        Haptic.Using = DB.Setting.IsHapticMute;
    }

    private async UniTask SettingLanuage()
    {
        var systemLanguage = Application.systemLanguage;
        Locale targetLocale = null;

        switch (systemLanguage)
        {
            case SystemLanguage.Korean:
                targetLocale = LocalizationSettings.AvailableLocales.GetLocale("ko");
                break;
            case SystemLanguage.Japanese:
                targetLocale = LocalizationSettings.AvailableLocales.GetLocale("ja");
                break;
            default:
                targetLocale = LocalizationSettings.AvailableLocales.GetLocale("en");
                break;
        }
        
        if (targetLocale != null)
        {
            await LocalizationSettings.InitializationOperation.Task;
            LocalizationSettings.SelectedLocale = targetLocale;
            Debug.Log($"[Localization] Locale set to: {targetLocale.Identifier.Code}");
        }
    }
}