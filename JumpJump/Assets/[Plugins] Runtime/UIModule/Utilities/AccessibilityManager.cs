using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 접근성 옵션 관리 시스템
/// </summary>
public class AccessibilityManager : MonoBehaviour
{
    #region Singleton
    
    private static AccessibilityManager _instance;
    
    public static AccessibilityManager Instance
    {
        get
        {
            if (_instance != null) return _instance;
            GameObject go = new GameObject("AccessibilityManager");
            _instance = go.AddComponent<AccessibilityManager>();
            DontDestroyOnLoad(go);
            return _instance;
        }
    }
    
    #endregion
    
    [Header("텍스트 설정")]
    [SerializeField, Range(0.8f, 1.5f)] private float textScaleFactor = 1.0f;
    
    [Header("색상 설정")]
    [SerializeField] private bool highContrastMode;
    [SerializeField] private Color highContrastTextColor = Color.white;
    [SerializeField] private Color highContrastBackgroundColor = Color.black;
    
    [Header("입력 설정")]
    [SerializeField] private bool touchAreaEnlargement;
    [SerializeField, Range(1.0f, 1.5f)] private float touchAreaScale = 1.2f;
    
    [Header("햅틱 설정")]
    [SerializeField] private bool useHapticFeedback = true;
    
    // 접근성 변경 이벤트
    public event Action OnAccessibilityChanged;
    // 접근성 적용된 UI 컴포넌트 추적
   private readonly List<RectTransform> _registeredElements = new();
   
   private void Awake()
   {
       if (_instance != null && _instance != this)
       {
           Destroy(gameObject);
           return;
       }
       
       _instance = this;
       DontDestroyOnLoad(gameObject);
       
       // 설정 로드
       LoadAccessibilitySettings();
   }
   
   private void LoadAccessibilitySettings()
   {
       // PlayerPrefs나 다른 저장소에서 설정 로드
       textScaleFactor = PlayerPrefs.GetFloat("Accessibility_TextScale", 1.0f);
       highContrastMode = PlayerPrefs.GetInt("Accessibility_HighContrast", 0) == 1;
       touchAreaEnlargement = PlayerPrefs.GetInt("Accessibility_TouchArea", 0) == 1;
       touchAreaScale = PlayerPrefs.GetFloat("Accessibility_TouchAreaScale", 1.2f);
       useHapticFeedback = PlayerPrefs.GetInt("Accessibility_Haptic", 1) == 1;
   }
   
   /// <summary>
   /// 접근성 설정 저장
   /// </summary>
   public void SaveAccessibilitySettings()
   {
       PlayerPrefs.SetFloat("Accessibility_TextScale", textScaleFactor);
       PlayerPrefs.SetInt("Accessibility_HighContrast", highContrastMode ? 1 : 0);
       PlayerPrefs.SetInt("Accessibility_TouchArea", touchAreaEnlargement ? 1 : 0);
       PlayerPrefs.SetFloat("Accessibility_TouchAreaScale", touchAreaScale);
       PlayerPrefs.SetInt("Accessibility_Haptic", useHapticFeedback ? 1 : 0);
       PlayerPrefs.Save();
       
       // 설정 변경 알림
       OnAccessibilityChanged?.Invoke();
   }
   
   /// <summary>
   /// UI 요소에 접근성 설정 적용
   /// </summary>
   /// <param name="element">대상 UI 요소</param>
   public void ApplyAccessibility(RectTransform element)
   {
       if (element == null) return;
       
       // 등록된 요소가 아니면 추가
       if (!_registeredElements.Contains(element)) _registeredElements.Add(element);
       
       // 텍스트 크기 적용
       TMP_Text tmpText = element.GetComponent<TMP_Text>();
       if (tmpText != null)
       {
           // 원래 폰트 크기에 스케일 적용
           float originalSize = tmpText.GetInstanceID().GetHashCode() % 1000 % 20 + 20; // 해시를 통한 원본 크기 예측
           tmpText.fontSize = originalSize * textScaleFactor;
       }
       
       // 텍스트 대비 적용
       if (highContrastMode)
       {
           if (tmpText != null) tmpText.color = highContrastTextColor;
           Image image = element.GetComponent<Image>();
           if (image != null && !image.CompareTag("IgnoreAccessibility")) image.color = highContrastBackgroundColor;
       }
       
       // 터치 영역 확장
       if (!touchAreaEnlargement) return;
       Button button = element.GetComponent<Button>();
       if (button == null) return;
       // 시각적 크기 변경 없이 콜라이더 확장
       BoxCollider2D collider2D = button.GetComponent<BoxCollider2D>();
       if (collider2D == null) collider2D = button.gameObject.AddComponent<BoxCollider2D>();
       // RectTransform 기준으로 콜라이더 크기 설정
       collider2D.size = element.rect.size * touchAreaScale;
   }
   
   /// <summary>
   /// 등록된 모든 UI 요소에 접근성 설정 적용
   /// </summary>
   public void ApplyAllRegisteredElements()
   {
       // 더 이상 존재하지 않는 요소 필터링
       _registeredElements.RemoveAll(e => e == null);
       
       foreach (var element in _registeredElements)
       {
           ApplyAccessibility(element);
       }
   }
   
   /// <summary>
   /// 텍스트 크기 조정
   /// </summary>
   /// <param name="scaleFactor">크기 비율 (0.8 ~ 1.5)</param>
   public void SetTextScale(float scaleFactor)
   {
       textScaleFactor = Mathf.Clamp(scaleFactor, 0.8f, 1.5f);
       SaveAccessibilitySettings();
       ApplyAllRegisteredElements();
   }
   
   /// <summary>
   /// 대비 모드 설정
   /// </summary>
   /// <param name="enable">활성화 여부</param>
   public void SetHighContrast(bool enable)
   {
       highContrastMode = enable;
       SaveAccessibilitySettings();
       ApplyAllRegisteredElements();
   }
   
   /// <summary>
   /// 햅틱 피드백 설정
   /// </summary>
   /// <param name="enable">활성화 여부</param>
   public void SetHapticFeedback(bool enable)
   {
       useHapticFeedback = enable;
       SaveAccessibilitySettings();
   }
   
   /// <summary>
   /// 햅틱 피드백 사용 여부 반환
   /// </summary>
   public bool UseHapticFeedback => useHapticFeedback;
}