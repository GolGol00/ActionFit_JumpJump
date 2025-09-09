using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace UserInterface.UIModule.Animation.Actions
{
    /// <summary>
    /// UI 트윈 애니메이션 액션 인터페이스
    /// 모든 트윈 액션은 이 인터페이스를 구현해야 합니다.
    /// </summary>
    public interface ITweenAction
    {
        /// <summary>
        /// 트윈 초기 설정 (비동기 메서드)
        /// </summary>
        /// <param name="transform">애니메이션을 적용할 RectTransform</param>
        /// <param name="cancellationToken">비동기 작업 취소를 위한 토큰</param>
        UniTask TweenSetAsync(RectTransform transform, CancellationToken cancellationToken = default);
        
        /// <summary>
        /// 트윈 열기 애니메이션 실행 (비동기 메서드)
        /// </summary>
        /// <param name="cancellationToken">비동기 작업 취소를 위한 토큰</param>
        /// <returns>애니메이션 성공 여부</returns>
        UniTask<bool> PlayTweenAsync(CancellationToken cancellationToken = default);
        
        /// <summary>
        /// 트윈 닫기 애니메이션 실행 (비동기 메서드)
        /// </summary>
        /// <param name="cancellationToken">비동기 작업 취소를 위한 토큰</param>
        /// <returns>애니메이션 성공 여부</returns>
        UniTask<bool> CloseTweenAsync(CancellationToken cancellationToken = default);
    }
}