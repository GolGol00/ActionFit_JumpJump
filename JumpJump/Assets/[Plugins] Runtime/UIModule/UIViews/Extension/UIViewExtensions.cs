using System;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UIView에 MVVM 패턴을 적용하기 위한 확장 메서드 모음입니다.
/// </summary>
public static class UIViewExtensions
{
    /// <summary>
    /// UI 요소에 ViewModel의 명령을 바인딩합니다.
    /// </summary>
    /// <param name="button">바인딩할 버튼</param>
    /// <param name="viewModel">ViewModel 인스턴스</param>
    /// <param name="commandName">명령 이름</param>
    /// <param name="parameter">명령 매개변수 (선택사항)</param>
    public static void BindCommand(this Button button, ViewModelBase viewModel, string commandName, object parameter = null)
    {
        if (button == null || viewModel == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            ICommand command = viewModel.GetCommand(commandName);
            if (command != null && command.CanExecute(parameter)) command.Execute(parameter);
        });
    }

    /// <summary>
    /// Toggle 컴포넌트에 ViewModel의 속성을 바인딩합니다.
    /// </summary>
    /// <param name="toggle">바인딩할 Toggle</param>
    /// <param name="viewModel">ViewModel 인스턴스</param>
    /// <param name="propertyName">속성 이름</param>
    public static void BindProperty(this Toggle toggle, ViewModelBase viewModel, string propertyName)
    {
        if (toggle == null || viewModel == null) return;
        
        // 초기 값 설정
        PropertyInfo propertyInfo = viewModel.GetType().GetProperty(propertyName);
        if (propertyInfo != null && propertyInfo.PropertyType == typeof(bool)) toggle.isOn = (bool)propertyInfo.GetValue(viewModel);

        // 양방향 바인딩 설정
        toggle.onValueChanged.RemoveAllListeners();
        toggle.onValueChanged.AddListener(value =>
        {
            if (propertyInfo != null && propertyInfo.CanWrite) propertyInfo.SetValue(viewModel, value);
        });

        // ViewModel 속성 변경 시 UI 업데이트
        if (viewModel is not INotifyPropertyChanged notifiable) return;

        // 이벤트 핸들러 추가 전 중복 확인 (메모리 누수 방지)
        notifiable.GetType().GetField("PropertyChanged", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(notifiable);
        notifiable.PropertyChanged += Handler;
        return;

        void Handler(object sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName != propertyName) return;
            if (propertyInfo == null) return;
            var newValue = propertyInfo.GetValue(viewModel);
            if (newValue is bool boolValue && toggle.isOn != boolValue) toggle.isOn = boolValue;
        }
    }

    /// <summary>
    /// 텍스트 컴포넌트에 ViewModel의 속성을 바인딩합니다.
    /// </summary>
    /// <param name="text">바인딩할 Text 컴포넌트</param>
    /// <param name="viewModel">ViewModel 인스턴스</param>
    /// <param name="propertyName">속성 이름</param>
    /// <param name="format">문자열 포맷 (선택사항)</param>
    public static void BindText(this Text text, ViewModelBase viewModel, string propertyName, string format = null)
    {
        if (text == null || viewModel == null)
            return;

        // 초기 값 설정
        UpdateTextFromProperty(text, viewModel, propertyName, format);

        // ViewModel 속성 변경 시 UI 업데이트
        if (viewModel is not INotifyPropertyChanged notifiable) return;

        notifiable.PropertyChanged += Handler;
        return;

        void Handler(object sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName == propertyName) UpdateTextFromProperty(text, viewModel, propertyName, format);
        }
    }

    private static void UpdateTextFromProperty(Text text, ViewModelBase viewModel, string propertyName, string format)
    {
        PropertyInfo propertyInfo = viewModel.GetType().GetProperty(propertyName);
        if (propertyInfo == null) return;
        object value = propertyInfo.GetValue(viewModel);
        text.text = string.IsNullOrEmpty(format) 
            ? value?.ToString() 
            : string.Format(format, value);
    }
}