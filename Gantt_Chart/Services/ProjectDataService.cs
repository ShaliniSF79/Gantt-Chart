using System.Collections.ObjectModel;
using ProjectFlow.Models;

namespace ProjectFlow;

/// <summary>Builds the sample "E-Commerce Application Development" tasks. Dates are relative to today.</summary>
public class ProjectDataService
{
    public const string ProjectName = "E-Commerce Application Development";

    public ObservableCollection<ProjectTask> CreateTasks()
    {
        var start = NextWorkingDay(DateTime.Today);

        // Only the dependencies and durations are set: the Gantt's own scheduler places every
        // dependent task after its predecessor and rolls the dates and progress up into the phases.
        var planning = Phase(1, "Planning",
            Task(6, "Requirements Gathering", start, 3, 100, null),
            Task(7, "Project Approval", start, 2, 100, "6FS"),
            Milestone(8, "Requirements Approved", start, 100, "7FS"));

        var design = Phase(2, "Design",
            Task(9, "UI Design", start, 5, 100, "8FS"),
            Task(10, "Design Review", start, 2, 12.5, "9FS"),
            Milestone(11, "Design Finalized", start, 0, "10FS"));

        var development = Phase(3, "Development",
            Task(12, "Feature Implementation", start, 10, 60, "11FS"),
            Task(13, "Integration", start, 5, 0, "12FS"),
            Milestone(14, "Development Completed", start, 0, "13FS"));

        var testing = Phase(4, "Testing",
            Task(15, "Functional Testing", start, 5, 0, "14FS"),
            Task(16, "Bug Fixes", start, 3, 0, "15FS"));

        var deployment = Phase(5, "Deployment",
            Task(17, "Release Preparation", start, 2, 0, "16FS"),
            Task(18, "Production Deployment", start, 1, 0, "17FS"),
            Milestone(19, "Production Release", start, 0, "18FS"));

        return new ObservableCollection<ProjectTask> { planning, design, development, testing, deployment };
    }

    private static DateTime NextWorkingDay(DateTime date)
    {
        while (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) date = date.AddDays(1);
        return date.Date;
    }

    private static ProjectTask Phase(int id, string name, params ProjectTask[] children)
    {
        var phase = new ProjectTask { Id = id, Name = name };
        foreach (var child in children) phase.Children.Add(child);
        return phase;
    }

    private static ProjectTask Task(int id, string name, DateTime start, double days, double progress, string? dependency) => new()
    {
        Id = id,
        Name = name,
        StartDate = start,
        Duration = days,
        Progress = progress,
        Dependency = dependency
    };

    private static ProjectTask Milestone(int id, string name, DateTime start, double progress, string? dependency) => new()
    {
        Id = id,
        Name = name,
        StartDate = start,
        Duration = 0,
        Progress = progress,
        Dependency = dependency,
        IsMilestone = true
    };
}