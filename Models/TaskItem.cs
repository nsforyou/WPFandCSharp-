using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfFrontend.Models;

/// <summary>
/// 任务状态枚举 — 直接使用中文值，XAML 绑定时可原样显示
/// </summary>
public enum TaskState
{
    待办,
    进行中,
    已完成
}

/// <summary>
/// 任务数据模型。
/// 实现 INotifyPropertyChanged 以支持 WPF 双向数据绑定：
/// 当属性值变更时自动通知 UI 刷新。
/// </summary>
public class TaskItem : INotifyPropertyChanged
{
    // 私有字段 — 每个属性的后备存储
    private string _title = string.Empty;
    private TaskState _status;
    private DateTime _deadline;
    private int _priority;

    /// <summary>任务唯一标识，创建时自动生成 GUID</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>任务标题</summary>
    public string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(); }
    }

    /// <summary>任务状态：待办 / 进行中 / 已完成</summary>
    public TaskState Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    /// <summary>截止日期</summary>
    public DateTime Deadline
    {
        get => _deadline;
        set { _deadline = value; OnPropertyChanged(); }
    }

    /// <summary>优先级：1=低, 2=中, 3=高</summary>
    public int Priority
    {
        get => _priority;
        set { _priority = value; OnPropertyChanged(); }
    }

    // ── INotifyPropertyChanged 实现 ──

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// 触发属性变更通知。
    /// CallerMemberName 自动填充调用方属性名，无需硬编码字符串。
    /// </summary>
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
