
using AventraTaskTracker.Api.Models;
using TaskStatus = AventraTaskTracker.Api.Models.TaskStatus;

namespace AventraTaskTracker.Api.Data;

public static class InMemoryDataStore
{
    public static List<Project> Projects { get; } = new()
    {
        new Project
        {
            Id = 1,
            Name = "Website Redesign",
            Description = "Redesign the company website with a modern interface.",
            CreatedAt = DateTime.UtcNow,
            Tasks = new List<TaskItem>
            {
                new TaskItem
                {
                    Id = 1,
                    ProjectId = 1,
                    Title = "Create wireframes",
                    Description = "Prepare website wireframes.",
                    Status = TaskStatus.Done,
                    DueDate = DateTime.UtcNow.AddDays(3)
                },
                new TaskItem
                {
                    Id = 2,
                    ProjectId = 1,
                    Title = "Design homepage",
                    Description = "Create the homepage UI design.",
                    Status = TaskStatus.InProgress,
                    DueDate = DateTime.UtcNow.AddDays(7)
                }
            }
        },

        new Project
        {
            Id = 2,
            Name = "Mobile App Development",
            Description = "Develop a mobile application for customers.",
            CreatedAt = DateTime.UtcNow,
            Tasks = new List<TaskItem>
            {
                new TaskItem
                {
                    Id = 3,
                    ProjectId = 2,
                    Title = "Set up development environment",
                    Description = "Configure the development tools.",
                    Status = TaskStatus.Done,
                    DueDate = DateTime.UtcNow.AddDays(2)
                },
                new TaskItem
                {
                    Id = 4,
                    ProjectId = 2,
                    Title = "Develop login functionality",
                    Description = "Implement user authentication.",
                    Status = TaskStatus.Todo,
                    DueDate = DateTime.UtcNow.AddDays(10)
                }
            }
        }
    };
}
