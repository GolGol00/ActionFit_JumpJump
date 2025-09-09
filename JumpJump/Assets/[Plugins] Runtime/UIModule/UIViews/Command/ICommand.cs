using System;

/// <summary>
/// MVVM 패턴에서 View와 ViewModel 사이의 명령을 정의하는 인터페이스입니다.
/// </summary>
public interface ICommand
{
    /// <summary>
    /// 명령의 실행 가능 여부가 변경될 때 발생하는 이벤트입니다.
    /// </summary>
    event EventHandler CanExecuteChanged;
    
    /// <summary>
    /// 명령이 현재 실행 가능한지 확인합니다.
    /// </summary>
    /// <param name="parameter">명령 매개변수</param>
    /// <returns>실행 가능 여부</returns>
    bool CanExecute(object parameter);
    
    /// <summary>
    /// 명령을 실행합니다.
    /// </summary>
    /// <param name="parameter">명령 매개변수</param>
    void Execute(object parameter);
}