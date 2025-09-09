using System;
using System.Collections.Generic;
using UnityEngine;

namespace UserInterface.UIModule.Extensions
{
    public static class InputControlUtility
    {
        // 마지막 액션 시간 기록
        private static readonly Dictionary<string, float> LastActionTimes = new();
        // 활성화된 액션 추적
        private static readonly HashSet<string> ActiveActions = new();

        /// <summary>
        /// 간격 기반 쓰로틀링 - 지정된 시간 내 중복 처리 방지
        /// </summary>
        /// <param name="actionId">액션 식별자</param>
        /// <param name="interval">허용 간격(초)</param>
        /// <returns>처리 가능 여부</returns>
        public static bool Throttle(string actionId, float interval = 0.3f)
        {
            float currentTime = Time.unscaledTime;
            if (LastActionTimes.TryGetValue(actionId, out float lastTime) && !(currentTime - lastTime >= interval)) return false;
            LastActionTimes[actionId] = currentTime;
            return true;

        }

        /// <summary>
        /// 상태 기반 디바운싱 - 액션 완료까지 추가 처리 방지
        /// </summary>
        /// <param name="actionId">액션 식별자</param>
        /// <returns>처리 가능 여부 및 종료 콜백</returns>
        public static (bool canProcess, Action complete) Debounce(string actionId)
        {
            if (!ActiveActions.Add(actionId)) return (false, null);
            return (true, CompleteCallback);
            void CompleteCallback() => ActiveActions.Remove(actionId);
        }

        /// <summary>
        /// 모든 제어 데이터 초기화
        /// </summary>
        public static void Reset()
        {
            LastActionTimes.Clear();
            ActiveActions.Clear();
        }
    }
}