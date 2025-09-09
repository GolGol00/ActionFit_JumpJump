using UnityEngine;

/// <summary>
/// UI의 열기 타입을 지정합니다.
/// Single: 기존 UI를 모두 닫고 새로운 UI만 표시
/// Stack: 기존 UI 위에 새로운 UI 추가
/// </summary>
[Tooltip("UI의 열기 타입을 지정\nSingle: 기존 UI를 모두 닫고 새로운 UI만 표시\nStack: 기존 UI 위에 새로운 UI 추가")]
public enum UIOpenPolicy { Single, Stack, Ignore}

/// <summary>
/// UI의 닫기 타입을 지정합니다.
/// Deactivate: UI를 비활성화
/// Destroy: UI를 파괴
/// </summary>
[Tooltip("UI의 닫기 타입을 지정\nDeactivate: UI를 비활성화\nDestroy: UI를 파괴")]
public enum UIDestroyPolicy { Deactivate, Destroy }

/// <summary>
/// UI 애니메이션 타입을 정의합니다.
/// 각 타입은 서로 다른 애니메이션 효과를 제공합니다.
/// </summary>
[Tooltip("UI 애니메이션 타입 정의\n" +
         "None: 애니메이션 없음\n" +
         "Scale: 크기 변경 애니메이션\n" +
         "UpDown: 위에서 아래로 이동\n" +
         "DownUp: 아래에서 위로 이동\n" +
         "LeftRight: 왼쪽에서 오른쪽으로 이동\n" +
         "RightLeft: 오른쪽에서 왼쪽으로 이동\n" +
         "Fade: 페이드 인/아웃 애니메이션\n" +
         "Bounce: 탄성 있는 바운스 애니메이션\n" +
         "Modal: 모달 팝업 애니메이션 (스케일+회전)\n" +
         "Popup: 슬라이드 업 팝업 애니메이션\n" +
         "Rotation: 회전 애니메이션\n" +
         "Elastic: 고무줄처럼 늘어나는 애니메이션")]
public enum UITweenType
{ 
    None,       // 애니메이션 없음
    Scale,      // 크기 변경 애니메이션
    UpDown,     // 위에서 아래로 이동
    DownUp,     // 아래에서 위로 이동
    LeftRight,  // 왼쪽에서 오른쪽으로 이동
    RightLeft,  // 오른쪽에서 왼쪽으로 이동
    Fade,       // 페이드 인/아웃 애니메이션
    Bounce,     // 탄성 있는 바운스 애니메이션
    Modal,      // 모달 팝업 애니메이션 (스케일+회전)
    Popup,      // 슬라이드 업 팝업 애니메이션
    Rotation,   // 회전 애니메이션
    Elastic     // 고무줄처럼 늘어나는 애니메이션
}