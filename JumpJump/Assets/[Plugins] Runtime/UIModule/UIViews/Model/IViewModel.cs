/// <summary>
/// MVVM 패턴의 ViewModel을 정의하는 인터페이스입니다.
/// ViewModel은 View에 바인딩할 데이터와 명령을 제공합니다.
/// </summary>
public interface IViewModel
{
    /// <summary>
    /// ViewModel을 초기화합니다.
    /// 데이터 로드, 명령 등록 등의 초기 설정을 수행합니다.
    /// </summary>
    void Initialize();
    
    /// <summary>
    /// ViewModel의 리소스를 정리합니다.
    /// 이벤트 핸들러 제거, 리소스 해제 등을 수행합니다.
    /// </summary>
    void CleanUp();
}