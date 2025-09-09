# UI 애니메이션 시스템 가이드

ActionFit.UIFramework에서 제공하는 UI 애니메이션 시스템을 사용하는 방법을 안내합니다.

## 1. 시스템 개요

UI 애니메이션 시스템은 Strategy 패턴을 기반으로 다양한 애니메이션 효과를 쉽게 적용할 수 있게 해줍니다. 캐주얼 모바일 게임에 적합한 다양한 효과들이 포함되어 있습니다.

## 2. 애니메이션 유형

다음과 같은 애니메이션 유형이 제공됩니다:

| 유형 | 설명 |
|------|------|
| None | 애니메이션 없음 |
| Scale | 크기 변경 애니메이션 |
| UpDown | 위에서 아래로 이동 |
| DownUp | 아래에서 위로 이동 |
| LeftRight | 왼쪽에서 오른쪽으로 이동 |
| RightLeft | 오른쪽에서 왼쪽으로 이동 |
| Fade | 페이드 인/아웃 애니메이션 |
| Bounce | 탄성 있는 바운스 애니메이션 |
| Modal | 모달 팝업 애니메이션 (스케일+회전) |
| Popup | 슬라이드 업 팝업 애니메이션 |
| Rotation | 회전 애니메이션 |
| Elastic | 고무줄처럼 늘어나는 애니메이션 |

## 3. 사용 방법

### 3.1 Inspector에서 설정

UIView를 상속받은 클래스에서 Inspector를 통해 애니메이션 설정이 가능합니다:

1. `Animation Settings` 섹션:
    - `Use Animation`: 애니메이션 사용 여부
    - `Show Delay`: 열기 애니메이션 시작 전 지연 시간
    - `Hide Delay`: 닫기 애니메이션 시작 전 지연 시간

2. `Open Settings` 섹션:
    - `Tween Type`: 사용할 애니메이션 타입 선택

### 3.2 코드에서 설정

UIView를 상속받은 클래스에서 코드를 통해 다음과 같이 설정할 수 있습니다:

```csharp
public class MyCustomUIView : UIView
{
    [SerializeField] private UITweenType customTweenType = UITweenType.Bounce;
    
    public override void Initialize()
    {
        base.Initialize();
        
        // 필요에 따라 런타임에 애니메이션 타입 변경
        tweenType = customTweenType;
    }
}
```

### 3.3 새로운 애니메이션 추가

만약 새로운 애니메이션을 추가하고 싶다면:

1. `UITweenType` enum에 새로운 유형 추가:

```csharp
public enum UITweenType
{ 
    // 기존 타입들...
    MyNewAnimation
}
```

2. `ITweenAction`을 구현하는 새로운 클래스 작성:

```csharp
public class MyNewTweenAction : ITweenAction
{
    private Transform _transform;
    
    public void TweenSet(Transform transform)
    {
        _transform = transform;
        // 초기 설정
    }
    
    public void PlayTween(Action complete)
    {
        // 열기 애니메이션 구현
        
        // 완료 후 콜백 호출
        complete?.Invoke();
    }
    
    public void CloseTween(Action complete)
    {
        // 닫기 애니메이션 구현
        
        // 완료 후 콜백 호출
        complete?.Invoke();
    }
}
```

3. `UITweenSystem` 클래스에 새로운 액션 등록:

```csharp
public class UITweenSystem
{
    public UITweenSystem(IObjectResolver container)
    {
        // 기존 등록...
        RegisterTweenAction(UITweenType.MyNewAnimation, new MyNewTweenAction());
    }
}
```

## 4. 애니메이션 커스터마이징

각 애니메이션 클래스의 상수 값이나 이징 함수 등을 수정하여 효과를 조정할 수 있습니다:

```csharp
// 예: ScaleTweenAction 클래스에서
private const float AnimationDuration = 0.3f; // 애니메이션 지속 시간 조정

// 이징 함수 변경
_transform.DOScale(_originScale, AnimationDuration)
    .SetEase(Ease.OutElastic) // 다른 이징 함수로 변경
    .SetUpdate(true)
    .OnComplete(() => complete?.Invoke());
```

## 5. 최적화 팁

1. 불필요한 애니메이션은 비활성화하세요.
2. 단순한 UI의 경우 복잡한 애니메이션보다 기본 애니메이션을 사용하는 것이 성능에 좋습니다.
3. 자주 사용되는 UI는 미리 생성하여 재사용하는 것이 좋습니다.

## 6. 예제

### 모달 다이얼로그 설정 예제:

```csharp
public class ModalDialog : UIView
{
    protected override void OnInjected()
    {
        base.OnInjected();
        // 모달 다이얼로그에는 Modal 애니메이션이 적합
        tweenType = UITweenType.Modal;
    }
}
```

### 토스트 메시지 설정 예제:

```csharp
public class ToastMessage : UIView
{
    protected override void OnInjected()
    {
        base.OnInjected();
        // 토스트 메시지에는 Fade 애니메이션이 적합
        tweenType = UITweenType.Fade;
    }
}
```

---
# UI 시스템 MVVM 패턴 구현 가이드

## 개요

이 문서는 Unity 프로젝트에서 MVVM (Model-View-ViewModel) 패턴을 구현하는 방법에 대한 가이드입니다. MVVM 패턴은 UI 로직과 비즈니스 로직을 분리하여 테스트 가능성과 유지보수성을 향상시키는 아키텍처 패턴입니다.

## MVVM 구성 요소

### Model

- 데이터와 비즈니스 로직을 담당합니다.
- 게임의 상태, 데이터 액세스, 계산 로직 등이 포함됩니다.
- View나 ViewModel과 직접적인 의존성이 없어야 합니다.

### View

- UI 요소의 시각적 표현을 담당합니다.
- `UIView` 클래스와 그 파생 클래스가 이에 해당합니다.
- ViewModel의 데이터를 바인딩하여 표시합니다.
- 사용자 입력을 수신하고 ViewModel의 명령을 실행합니다.

### ViewModel

- View에 표시할 데이터를 제공합니다.
- Model의 데이터를 View에 표시하기 적합한 형태로 변환합니다.
- View의 명령을 처리하는 로직을 제공합니다.
- 속성 변경 알림을 통해 View에 데이터 변경을 통지합니다.

## 구현 방법
### 1. ViewModel 생성

모든 ViewModel은 `ViewModelBase` 클래스를 상속받아 구현합니다:

```csharp
public class MyViewModel : ViewModelBase
{
    private string _title;
    
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }
    
    public override void Initialize()
    {
        base.Initialize();
        Title = "My Screen";
        RegisterCommand("Close", new RelayCommand(() => /* 닫기 로직 */));
    }
}
```

### 2. View 생성

View는 `UIView` 클래스를 상속받아 구현합니다:

```csharp
public class MyView : UIView
{
    [SerializeField] private Text titleText;
    [SerializeField] private Button closeButton;
    
    protected override void InitializeBindings()
    {
        if (ViewModel is MyViewModel viewModel)
        {
            titleText.BindText(viewModel, nameof(viewModel.Title));
            closeButton.BindCommand(viewModel, "Close");
        }
    }
    
    public override void Initialize()
    {
        base.Initialize();
        
        // ViewModel이 없으면 생성
        if (ViewModel == null)
        {
            BindViewModel(new MyViewModel());
        }
    }
}
```

### 3. 바인딩 설정

`UIViewExtensions` 클래스에서 제공하는 확장 메서드를 사용하여 데이터 바인딩을 설정합니다:

- `BindText()`: 텍스트 컴포넌트에 데이터 바인딩
- `BindCommand()`: 버튼에 명령 바인딩
- `BindProperty()`: 토글 등 양방향 바인딩 설정

### 4. 이벤트 처리

ViewModel의 속성 변경 이벤트를 처리하여 UI를 업데이트합니다:

```csharp
((INotifyPropertyChanged)viewModel).PropertyChanged += (sender, args) =>
{
    if (args.PropertyName == "PropertyName")
    {
        // UI 업데이트 로직
    }
};
```

## 예제: 설정 화면 구현

### SettingsViewModel.cs
```csharp
public class SettingsViewModel : ViewModelBase
{
    private bool _soundEnabled;
    private float _musicVolume;
    
    public bool SoundEnabled
    {
        get => _soundEnabled;
        set => SetProperty(ref _soundEnabled, value);
    }
    
    public float MusicVolume
    {
        get => _musicVolume;
        set => SetProperty(ref _musicVolume, value);
    }
    
    public override void Initialize()
    {
        base.Initialize();
        
        // 설정 값 로드
        SoundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;
        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        
        // 저장 명령 등록
        RegisterCommand("Save", new RelayCommand(SaveSettings));
    }
    
    private void SaveSettings()
    {
        PlayerPrefs.SetInt("SoundEnabled", SoundEnabled ? 1 : 0);
        PlayerPrefs.SetFloat("MusicVolume", MusicVolume);
        PlayerPrefs.Save();
    }
}
```

### SettingsView.cs
```csharp
public class SettingsView : UIView
{
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Button saveButton;
    
    protected override void InitializeBindings()
    {
        if (ViewModel is SettingsViewModel viewModel)
        {
            soundToggle.BindProperty(viewModel, nameof(viewModel.SoundEnabled));
            
            // 슬라이더 바인딩 (수동 설정)
            musicSlider.value = viewModel.MusicVolume;
            musicSlider.onValueChanged.AddListener(value => viewModel.MusicVolume = value);
            
            saveButton.BindCommand(viewModel, "Save");
        }
    }
    
    public override void Initialize()
    {
        base.Initialize();
        BindViewModel(new SettingsViewModel());
    }
}
```

## 베스트 프랙티스

1. **단일 책임 원칙 준수**: 각 ViewModel은 단일 View에 대한 데이터와 명령만 처리해야 합니다.

2. **의존성 주입 사용**: 필요한 서비스를 ViewModel에 주입하여 테스트 가능성을 향상시킵니다.

3. **이벤트 구독 해제**: `CleanUp()` 메서드에서 모든 이벤트 구독을 해제하여 메모리 누수를 방지합니다.

4. **UI 로직 분리**: UI 관련 로직(애니메이션, 레이아웃 등)은 View에, 비즈니스 로직은 ViewModel에 배치합니다.

5. **모델 변경 시 알림**: Model의 데이터가 변경될 때 ViewModel에 알려 UI를 업데이트합니다.

## MVVM 패턴의 장점

1. **테스트 가능성**: ViewModel은 View와 독립적으로 테스트할 수 있습니다.

2. **코드 재사용**: 동일한 ViewModel을 여러 View에서 사용할 수 있습니다.

3. **유지보수 용이성**: UI와 비즈니스 로직이 분리되어 있어 코드 변경이 쉽습니다.

4. **병렬 개발**: UI 디자이너와 개발자가 독립적으로 작업할 수 있습니다.

MVVM 패턴을 올바르게 구현하면 UI 시스템의 확장성과 유지보수성이 크게 향상됩니다. 본 가이드를 참조하여 프로젝트에 MVVM 패턴을 적용해 보세요.