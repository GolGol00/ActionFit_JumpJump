using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using ProjectCore.Monetize;
using Scripts.Core.Data;
using UnityEngine;

/// <summary>
/// MVVM 패턴의 ViewModel 기본 구현입니다.
/// 속성 변경 알림과 명령 처리를 지원합니다.
/// </summary>
public abstract class ViewModelBase : IViewModel
{
    /// <summary>
    /// 속성 값이 변경될 때 발생하는 이벤트입니다.
    /// </summary>
    private readonly Dictionary<string, ICommand> _commands = new();

    /// <summary>
    /// ViewModel을 초기화합니다.
    /// </summary>
    public abstract void Initialize();

    /// <summary>
    /// ViewModel의 리소스를 정리합니다.
    /// </summary>
    public abstract void CleanUp();

    /// <summary>
    /// 명령을 등록합니다.
    /// </summary>
    /// <param name="commandName">명령 이름</param>
    /// <param name="command">명령 객체</param>
    protected void RegisterCommand(string commandName, ICommand command)
    {
        _commands[commandName] = command;
    }

    /// <summary>
    /// 명령을 가져옵니다.
    /// </summary>
    /// <param name="commandName">명령 이름</param>
    /// <returns>명령 객체 또는 null</returns>
    public ICommand GetCommand(string commandName)
    {
        return _commands.GetValueOrDefault(commandName);
    }
    
    /// <summary>
    /// 전면 광고 비동기 표시
    /// </summary>
    /// <returns>표시 결과</returns>
    private bool IsCanShow => Monetization.IsActivate && ADS.IsInitialize && !DB.IAP.AdRemove;
    protected async UniTask<bool> ShowInterstitialAsync(bool ignoreCondition)
    {
        if (!IsCanShow) return true;
        UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
        ADS.ShowInterstitial(result =>
        {
            if (result && !ignoreCondition)
            {
                InterstitialCondition.RemainTime = Time.time;
            }
            tcs.TrySetResult(result);
        }, ignoreCondition);
        return await tcs.Task;
    }
    
    
    
    /// <summary>
    /// 광고 보상 비디오 비동기 표시
    /// </summary>
    protected async UniTask<bool> ShowRewardVideoAsync()
    {
        UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
        ADS.ShowRewardVideo(result =>
        {
            if (result) InterstitialCondition.RemainTime = Time.time;
            tcs.TrySetResult(result);
        });
        return await tcs.Task;
    }
}