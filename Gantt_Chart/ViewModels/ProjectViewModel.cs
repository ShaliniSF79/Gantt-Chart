using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ProjectFlow.Models;

namespace ProjectFlow.ViewModels;

public sealed record TaskTip(string Title, string Status, string StatusColor, string Dates, string Detail);

/// <summary>
/// Supplies the Gantt's data. Add, edit, delete, expand/collapse and taskbar editing are done by the
/// Gantt itself, which writes its changes straight back into <see cref="Tasks"/>.
/// </summary>
public partial class ProjectViewModel : ObservableObject
{
    public ProjectViewModel(ProjectDataService data)
    {
        ProjectName = ProjectDataService.ProjectName;
        Tasks = data.CreateTasks();
    }

    [ObservableProperty] private string _projectName;

    /// <summary>Bound to SfGantt.DataSource.</summary>
    public ObservableCollection<ProjectTask> Tasks { get; }

    /// <summary>Content of the hover / tap tooltip for one task.</summary>
    public TaskTip GetTip(ProjectTask task)
    {
        var color = task.Status switch
        {
            Models.TaskStatus.Completed => "#4ADE80",
            Models.TaskStatus.Delayed => "#F87171",
            Models.TaskStatus.InProgress => "#60A5FA",
            _ => "#CBD5E1"
        };

        var dates = task.IsMilestone
            ? task.StartDate.ToString("ddd, dd MMM yyyy")
            : $"{task.StartDate:dd MMM yyyy} – {task.EndDate:dd MMM yyyy}";

        var detail = task.IsMilestone
            ? "Milestone"
            : task.Children.Count > 0
                ? $"Phase · {task.Children.Count(c => c.Progress >= 100)} of {task.Children.Count} tasks done"
                : $"{task.Duration:0.#} working day{(task.Duration == 1 ? "" : "s")} · {task.Progress:0.#}% complete";

        // "6FS" -> predecessor id 6
        var digits = new string((task.Dependency ?? "").TrimStart().TakeWhile(char.IsDigit).ToArray());
        if (int.TryParse(digits, out var predecessorId) &&
            Flatten(Tasks).FirstOrDefault(t => t.Id == predecessorId) is { } predecessor)
            detail += $"\nStarts after: {predecessor.Name}";

        return new TaskTip(task.Name, task.StatusText, color, dates, detail);
    }

    private static IEnumerable<ProjectTask> Flatten(IEnumerable<ProjectTask> tasks)
    {
        foreach (var task in tasks)
        {
            yield return task;
            foreach (var child in Flatten(task.Children)) yield return child;
        }
    }
}