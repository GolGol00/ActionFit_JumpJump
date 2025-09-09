using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// 안전한 비동기 작업 관리를 위한 유틸리티 클래스
/// </summary>
public class AsyncUtility : MonoBehaviour
{
    private static readonly ConditionalWeakTable<MonoBehaviour, CancellationTokenSource> TokenSources = new();

    /// <summary>
    /// 컴포넌트의 수명과 연결된 취소 토큰 가져오기
    /// </summary>
    /// <param name="owner">토큰 소유 컴포넌트</param>
    /// <returns>취소 토큰</returns>
    public static CancellationToken GetLinkedToken(MonoBehaviour owner)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        
        if (TokenSources.TryGetValue(owner, out var existingSource))
        {
            existingSource.Cancel();
            existingSource.Dispose();
        }

        CancellationTokenSource tokenSource = new CancellationTokenSource();
        TokenSources.AddOrUpdate(owner, tokenSource);
        
        return tokenSource.Token;
    }

    /// <summary>
    /// 컴포넌트 소유 토큰 취소 및 정리
    /// </summary>
    public static void CancelAndCleanup(MonoBehaviour owner)
    {
        if (owner == null) return;

        if (!TokenSources.TryGetValue(owner, out var source)) return;
        source.Cancel();
        source.Dispose();
        TokenSources.Remove(owner);
    }

    /// <summary>
    /// 지연 후 작업 실행 (안전한 취소 지원)
    /// </summary>
    public static async UniTask DelayedAction(MonoBehaviour owner, float seconds, Action action)
    {
        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(seconds), cancellationToken: GetLinkedToken(owner));
            if (owner != null && owner.gameObject.activeInHierarchy) action?.Invoke();
        }
        catch (OperationCanceledException)
        {
            // 취소 처리 - 로깅만 수행
            Debug.Log($"Delayed action for {owner.name} was cancelled");
        }
    }
}