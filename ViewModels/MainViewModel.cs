using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WpfFrontend.Models;
using WpfFrontend.Services;

namespace WpfFrontend.ViewModels;

/// <summary>
/// 主窗口 ViewModel — MVVM 架构的核心。
/// 持有所有可绑定属性和命令，View (MainWindow.xaml) 通过 DataContext 连接到本实例。
/// 实现 INotifyPropertyChanged，属性变更时自动驱动 UI 更新。
/// </summary>
public class MainViewModel : INotifyPropertyChanged
{
    private readonly TaskService _service = new();

    // ── 私有字段：新增任务表单的绑定源 ──

    private string _newTitle = string.Empty;
    private DateTime _newDeadline = DateTime.Today.AddDays(1);
    private int _newPriority = 1;
    private string _statusFilter = "全部";
    private string _searchKeyword = string.Empty;

    public MainViewModel()
    {
        _service.SeedSampleData();
        RefreshTaskList();

        // 创建命令：添加、删除（仅选中时可用）、刷新
        AddCommand = new RelayCommand(AddTask);
        DeleteCommand = new RelayCommand(DeleteTask, () => SelectedTask is not null);
        RefreshCommand = new RelayCommand(RefreshTaskList);
    }

    // ── 任务列表（ObservableCollection 会在增删时自动通知 UI） ──

    public ObservableCollection<TaskItem> TaskList { get; } = new();

    // ── DataGrid 选中项绑定 ──

    private TaskItem? _selectedTask;
    public TaskItem? SelectedTask
    {
        get => _selectedTask;
        set { _selectedTask = value; OnPropertyChanged(); }
    }

    // ── 新增表单：标题 ──

    public string NewTitle
    {
        get => _newTitle;
        set { _newTitle = value; OnPropertyChanged(); }
    }

    // ── 新增表单：截止日期 ──

    public DateTime NewDeadline
    {
        get => _newDeadline;
        set { _newDeadline = value; OnPropertyChanged(); }
    }

    // ── 新增表单：优先级（1-3） ──

    public int NewPriority
    {
        get => _newPriority;
        set { _newPriority = value; OnPropertyChanged(); }
    }

    // ── 工具栏：状态筛选（变更时自动刷新列表） ──

    public string StatusFilter
    {
        get => _statusFilter;
        set { _statusFilter = value; OnPropertyChanged(); RefreshTaskList(); }
    }

    // ── 工具栏：关键词搜索（变更时自动刷新列表） ──

    public string SearchKeyword
    {
        get => _searchKeyword;
        set { _searchKeyword = value; OnPropertyChanged(); RefreshTaskList(); }
    }

    // ── 统计栏：只读计算属性（仅 getter） ──

    public int TotalCount => _service.Tasks.Count;
    public int TodoCount => _service.GetCountByStatus(TaskState.待办);
    public int InProgressCount => _service.GetCountByStatus(TaskState.进行中);
    public int DoneCount => _service.GetCountByStatus(TaskState.已完成);
    public int OverdueCount => _service.GetOverdueCount();

    // ── 命令：XAML 按钮通过 Binding 绑定到这些属性 ──

    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }

    // ── 命令执行逻辑 ──

    /// <summary>添加任务：从绑定属性取值 → 写 Service → 清空表单 → 刷新列表</summary>
    private void AddTask()
    {
        if (string.IsNullOrWhiteSpace(NewTitle)) return;

        _service.AddTask(NewTitle, NewDeadline, NewPriority);
        NewTitle = string.Empty;
        NewPriority = 1;
        RefreshTaskList();
    }

    /// <summary>删除选中任务</summary>
    private void DeleteTask()
    {
        if (SelectedTask is null) return;
        _service.RemoveTask(SelectedTask.Id);
        RefreshTaskList();
    }

    /// <summary>
    /// 刷新任务列表与统计栏。
    /// 根据当前 SearchKeyword / StatusFilter 决定展示全部、搜索或筛选结果。
    /// </summary>
    private void RefreshTaskList()
    {
        List<TaskItem> source;

        if (!string.IsNullOrWhiteSpace(SearchKeyword))
            source = _service.Search(SearchKeyword);
        else if (StatusFilter != "全部")
            source = _service.FilterByStatus(Enum.Parse<TaskState>(StatusFilter));
        else
            source = _service.Tasks.ToList();

        TaskList.Clear();
        foreach (var t in source)
            TaskList.Add(t);

        // 刷新统计栏
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(TodoCount));
        OnPropertyChanged(nameof(InProgressCount));
        OnPropertyChanged(nameof(DoneCount));
        OnPropertyChanged(nameof(OverdueCount));
    }

    // ── INotifyPropertyChanged 实现 ──

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
