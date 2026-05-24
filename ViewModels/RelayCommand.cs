using System.Windows.Input;

namespace WpfFrontend.ViewModels;

/// <summary>
/// MVVM 通用命令实现。
/// 将 View 的按钮点击等操作委托到 ViewModel 的方法上，实现解耦。
/// 可选传入 canExecute 委托来控制按钮的启用/禁用状态。
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    /// <param name="execute">命令执行时要调用的方法</param>
    /// <param name="canExecute">判断命令是否可执行（null 表示始终可执行）</param>
    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    /// <summary>
    /// 订阅 WPF 全局 RequerySuggested 事件，
    /// 当焦点切换、按键等发生时自动重新评估 CanExecute。
    /// </summary>
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
    public void Execute(object? parameter) => _execute();
}
