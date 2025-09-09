using System;

/// <summary>
/// ICommand 인터페이스의 간단한 구현체로, 델리게이트를 통해 명령을 실행합니다.
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action<object> _execute;
    private readonly Predicate<object> _canExecute;

    /// <summary>
    /// 명령의 실행 가능 여부가 변경될 때 발생하는 이벤트입니다.
    /// </summary>
    public event EventHandler CanExecuteChanged;

    /// <summary>
    /// RelayCommand 인스턴스를 초기화합니다.
    /// </summary>
    /// <param name="execute">명령 실행 시 호출될 델리게이트</param>
    /// <param name="canExecute">명령 실행 가능 여부를 결정하는 델리게이트 (null 가능)</param>
    public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    /// <summary>
    /// 매개변수 없는 RelayCommand 인스턴스를 초기화합니다.
    /// </summary>
    /// <param name="execute">명령 실행 시 호출될 델리게이트</param>
    /// <param name="canExecute">명령 실행 가능 여부를 결정하는 델리게이트 (null 가능)</param>
    public RelayCommand(Action execute, Func<bool> canExecute = null) : this(p => execute(), canExecute == null ? null : p => canExecute()) { }

    /// <summary>
    /// 명령이 현재 실행 가능한지 확인합니다.
    /// </summary>
    /// <param name="parameter">명령 매개변수</param>
    /// <returns>실행 가능 여부</returns>
    public bool CanExecute(object parameter) =>  _canExecute == null || _canExecute(parameter);

    /// <summary>
    /// 명령을 실행합니다.
    /// </summary>
    /// <param name="parameter">명령 매개변수</param>
    public void Execute(object parameter) => _execute(parameter);

    /// <summary>
    /// CanExecuteChanged 이벤트를 발생시킵니다.
    /// </summary>
    public void RaiseCanExecuteChanged() =>  CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}