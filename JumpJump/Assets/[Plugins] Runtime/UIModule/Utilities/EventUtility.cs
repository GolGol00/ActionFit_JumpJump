using System;

/// <summary>
/// 이벤트 구독 및 해제를 안전하게 관리하는 유틸리티 클래스
/// </summary>
public static class EventUtility
{
    /// <summary>
    /// 이벤트 핸들러 중복 등록 방지를 위한 안전한 구독 메소드
    /// </summary>
    public static void SafeSubscribe<T>(ref EventHandler<T> eventObj, EventHandler<T> handler) where T : EventArgs
    {
        // 기존 핸들러가 있으면 제거 후 추가
        eventObj -= handler;
        eventObj += handler;
    }

    /// <summary>
    /// 이벤트 핸들러 안전한 해제 메소드
    /// </summary>
    public static void SafeUnsubscribe<T>(ref EventHandler<T> eventObj, EventHandler<T> handler) where T : EventArgs
    {
        if (eventObj != null) eventObj -= handler;
    }

    /// <summary>
    /// Action 타입 이벤트 안전한 구독
    /// </summary>
    public static void SafeSubscribe<T>(ref Action<T> eventObj, Action<T> handler)
    {
        eventObj -= handler;
        eventObj += handler;
    }

    /// <summary>
    /// Action 타입 이벤트 안전한 해제
    /// </summary>
    public static void SafeUnsubscribe<T>(ref Action<T> eventObj, Action<T> handler)
    {
        if (eventObj != null) eventObj -= handler;
    }
}