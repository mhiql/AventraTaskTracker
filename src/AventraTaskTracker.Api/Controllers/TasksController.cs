
using AventraTaskTracker.Api.Data;
using AventraTaskTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using TaskStatus = AventraTaskTracker.Api.Models.TaskStatus;

namespace AventraTaskTracker.Api.Controllers;

[ApiController]
[Route("api")]
public class TasksController : ControllerBase
{
    // GET: api/projects/1/tasks
    // Retrieve all tasks belonging to a project
    [HttpGet("projects/{projectId}/tasks")]
    public ActionResult<List<TaskItem>> GetProjectTasks(int projectId)
    {
        var project = InMemoryDataStore.Projects
            .FirstOrDefault(p => p.Id == projectId);

        if (project == null)
        {
            return NotFound(new
            {
                message = $"Project with ID {projectId} was not found."
            });
        }

        return Ok(project.Tasks);
    }

    // GET: api/tasks/1
    // Retrieve a task by ID
    [HttpGet("tasks/{id}")]
    public ActionResult<TaskItem> GetTask(int id)
    {
        var task = InMemoryDataStore.Projects
            .SelectMany(p => p.Tasks)
            .FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            return NotFound(new
            {
                message = $"Task with ID {id} was not found."
            });
        }

        return Ok(task);
    }

    // POST: api/projects/1/tasks
    // Create a new task under a project
    [HttpPost("projects/{projectId}/tasks")]
    public ActionResult<TaskItem> CreateTask(
        int projectId,
        TaskItem task)
    {
        var project = InMemoryDataStore.Projects
            .FirstOrDefault(p => p.Id == projectId);

        if (project == null)
        {
            return NotFound(new
            {
                message = $"Project with ID {projectId} was not found."
            });
        }

        if (string.IsNullOrWhiteSpace(task.Title))
        {
            return BadRequest(new
            {
                message = "Task title is required."
            });
        }

        if (!Enum.IsDefined(typeof(TaskStatus), task.Status))
        {
            return BadRequest(new
            {
                message = "Invalid task status."
            });
        }

        int newId = InMemoryDataStore.Projects
            .SelectMany(p => p.Tasks)
            .Select(t => t.Id)
            .DefaultIfEmpty(0)
            .Max() + 1;

        var newTask = new TaskItem
        {
            Id = newId,
            ProjectId = projectId,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            DueDate = task.DueDate,
            CreatedAt = DateTime.UtcNow
        };

        project.Tasks.Add(newTask);

        return CreatedAtAction(
            nameof(GetTask),
            new { id = newTask.Id },
            newTask
        );
    }

    // PUT: api/tasks/1
    // Update an existing task
    [HttpPut("tasks/{id}")]
    public IActionResult UpdateTask(int id, TaskItem updatedTask)
    {
        var task = InMemoryDataStore.Projects
            .SelectMany(p => p.Tasks)
            .FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            return NotFound(new
            {
                message = $"Task with ID {id} was not found."
            });
        }

        if (string.IsNullOrWhiteSpace(updatedTask.Title))
        {
            return BadRequest(new
            {
                message = "Task title is required."
            });
        }

        if (!Enum.IsDefined(typeof(TaskStatus), updatedTask.Status))
        {
            return BadRequest(new
            {
                message = "Invalid task status."
            });
        }

        task.Title = updatedTask.Title;
        task.Description = updatedTask.Description;
        task.Status = updatedTask.Status;
        task.DueDate = updatedTask.DueDate;

        return NoContent();
    }

    // DELETE: api/tasks/1
    // Delete an existing task
    [HttpDelete("tasks/{id}")]
    public IActionResult DeleteTask(int id)
    {
        var project = InMemoryDataStore.Projects
            .FirstOrDefault(p => p.Tasks.Any(t => t.Id == id));

        if (project == null)
        {
            return NotFound(new
            {
                message = $"Task with ID {id} was not found."
            });
        }

        var task = project.Tasks.First(t => t.Id == id);

        project.Tasks.Remove(task);

        return NoContent();
    }
}
