using WpfFrontend.Models;

namespace WpfFrontend.Services;

/// <summary>
/// 任务业务逻辑层。
/// 管理内存中的任务集合，提供 CRUD、筛选、搜索和统计功能。
/// 真实项目中可替换为数据库持久化实现。
/// </summary>
public class TaskService
{
    // 任务内存存储 — 仅通过 IReadOnlyList 暴露给外部，防止直接修改
    private readonly List<TaskItem> _tasks = new();

    /// <summary>以只读形式暴露任务集合</summary>
    public IReadOnlyList<TaskItem> Tasks => _tasks.AsReadOnly();

    /// <summary>新增任务，默认状态为"待办"</summary>
    public TaskItem AddTask(string title, DateTime deadline, int priority = 1)
    {
        var task = new TaskItem
        {
            Title = title,
            Deadline = deadline,
            Priority = priority,
            Status = TaskState.待办
        };
        _tasks.Add(task);
        return task;
    }

    /// <summary>按 GUID 删除任务，删除成功返回 true</summary>
    public bool RemoveTask(Guid id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return false;
        _tasks.Remove(task);
        return true;
    }

    /// <summary>按 GUID 更新任务的全部字段</summary>
    public TaskItem? UpdateTask(Guid id, string title, TaskState status, DateTime deadline, int priority)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return null;

        task.Title = title;
        task.Status = status;
        task.Deadline = deadline;
        task.Priority = priority;
        return task;
    }

    /// <summary>按状态筛选任务</summary>
    public List<TaskItem> FilterByStatus(TaskState status)
        => _tasks.Where(t => t.Status == status).ToList();

    /// <summary>按关键词搜索标题（忽略大小写）</summary>
    public List<TaskItem> Search(string keyword)
        => _tasks.Where(t => t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

    /// <summary>统计指定状态的任务数量</summary>
    public int GetCountByStatus(TaskState status)
        => _tasks.Count(t => t.Status == status);

    /// <summary>统计逾期任务数量：未完成 且 截止日期早于今天</summary>
    public int GetOverdueCount()
        => _tasks.Count(t => t.Status != TaskState.已完成 && t.Deadline < DateTime.Today);

    /// <summary>填充示例数据，方便开发和演示</summary>
    public void SeedSampleData()
    {
        AddTask("完成 WPF 项目架构设计", DateTime.Today.AddDays(3), 3);
        AddTask("编写后端 Service 层代码", DateTime.Today.AddDays(1), 2);
        AddTask("实现数据绑定与 MVVM 模式", DateTime.Today.AddDays(5), 1);
        AddTask("添加单元测试覆盖核心逻辑", DateTime.Today.AddDays(7), 2);
        AddTask("修复数据库连接超时 Bug", DateTime.Today.AddDays(-1), 3);
    }
}
