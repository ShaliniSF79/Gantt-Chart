using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ProjectFlow.Models;

public enum TaskStatus
{
    NotStarted,
    InProgress,
    Completed,
    Delayed
}

/// <summary>
/// One row of the Gantt. The property names are the ones mapped in GanttTaskFields (MainPage.xaml).
/// </summary>
public partial class ProjectTask : ObservableObject
{
    [ObservableProperty] private int _id;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private DateTime _startDate;
    [ObservableProperty] private DateTime _endDate;
    [ObservableProperty] private double _duration;
    [ObservableProperty] private double _progress;

    /// <summary>Predecessor in Gantt syntax, for example "6FS" (finish-to-start after task 6).</summary>
    [ObservableProperty] private string? _dependency;

    [ObservableProperty] private bool _isMilestone;

    /// <summary>Text shown next to the taskbar, for example "In Progress" or "Completed · 3/3".</summary>
    [ObservableProperty] private string _statusText = "Not Started";

    public TaskStatus Status { get; private set; } = TaskStatus.NotStarted;

    /// <summary>Child tasks of a phase; empty for leaf tasks and milestones.</summary>
    public ObservableCollection<ProjectTask> Children { get; set; } = new();

    public ProjectTask()
    {
        Children.CollectionChanged += OnChildrenChanged;
    }

    partial void OnProgressChanged(double value) => UpdateStatus();
    partial void OnEndDateChanged(DateTime value) => UpdateStatus();

    // A phase's label depends on its children, so it listens to them (including tasks added from the Gantt dialog).
    private void OnChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems != null)
            foreach (ProjectTask child in e.OldItems) child.PropertyChanged -= OnChildPropertyChanged;
        if (e.NewItems != null)
            foreach (ProjectTask child in e.NewItems) child.PropertyChanged += OnChildPropertyChanged;
        UpdateStatus();
    }

    private void OnChildPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(Status) or nameof(Progress) or nameof(StatusText)) UpdateStatus();
    }

    private void UpdateStatus()
    {
        if (Children.Count > 0)
        {
            var done = Children.Count(c => c.Progress >= 100);
            Status = done == Children.Count ? TaskStatus.Completed
                   : Children.Any(c => c.Status == TaskStatus.Delayed) ? TaskStatus.Delayed
                   : Children.Any(c => c.Progress > 0) ? TaskStatus.InProgress
                   : TaskStatus.NotStarted;
            StatusText = $"{Label(Status)} · {done}/{Children.Count}";
            return;
        }

        Status = Progress >= 100 ? TaskStatus.Completed
               : EndDate != default && EndDate.Date < DateTime.Today ? TaskStatus.Delayed
               : Progress > 0 ? TaskStatus.InProgress
               : TaskStatus.NotStarted;
        StatusText = Label(Status);
    }

    private static string Label(TaskStatus status) => status switch
    {
        TaskStatus.Completed => "Completed",
        TaskStatus.Delayed => "Delayed",
        TaskStatus.InProgress => "In Progress",
        _ => "Not Started"
    };
}