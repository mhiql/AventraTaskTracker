
using AventraTaskTracker.Api.Data;
using AventraTaskTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace AventraTaskTracker.Api.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    // GET: api/projects
    // Retrieve all projects
    [HttpGet]
    public ActionResult<List<Project>> GetProjects()
    {
        return Ok(InMemoryDataStore.Projects);
    }

    // GET: api/projects/1
    // Retrieve a project by ID
    [HttpGet("{id}")]
    public ActionResult<Project> GetProject(int id)
    {
        var project = InMemoryDataStore.Projects
            .FirstOrDefault(p => p.Id == id);

        if (project == null)
        {
            return NotFound(new
            {
                message = $"Project with ID {id} was not found."
            });
        }

        return Ok(project);
    }

    // POST: api/projects
    // Create a new project
    [HttpPost]
    public ActionResult<Project> CreateProject(Project project)
    {
        if (string.IsNullOrWhiteSpace(project.Name))
        {
            return BadRequest(new
            {
                message = "Project name is required."
            });
        }

        int newId = InMemoryDataStore.Projects.Count > 0
            ? InMemoryDataStore.Projects.Max(p => p.Id) + 1
            : 1;

        var newProject = new Project
        {
            Id = newId,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = DateTime.UtcNow,
            Tasks = new List<TaskItem>()
        };

        InMemoryDataStore.Projects.Add(newProject);

        return CreatedAtAction(
            nameof(GetProject),
            new { id = newProject.Id },
            newProject
        );
    }

    // PUT: api/projects/1
    // Update an existing project
    [HttpPut("{id}")]
    public IActionResult UpdateProject(int id, Project updatedProject)
    {
        var project = InMemoryDataStore.Projects
            .FirstOrDefault(p => p.Id == id);

        if (project == null)
        {
            return NotFound(new
            {
                message = $"Project with ID {id} was not found."
            });
        }

        if (string.IsNullOrWhiteSpace(updatedProject.Name))
        {
            return BadRequest(new
            {
                message = "Project name is required."
            });
        }

        project.Name = updatedProject.Name;
        project.Description = updatedProject.Description;

        return NoContent();
    }

    // DELETE: api/projects/1
    // Delete an existing project
    [HttpDelete("{id}")]
    public IActionResult DeleteProject(int id)
    {
        var project = InMemoryDataStore.Projects
            .FirstOrDefault(p => p.Id == id);

        if (project == null)
        {
            return NotFound(new
            {
                message = $"Project with ID {id} was not found."
            });
        }

        InMemoryDataStore.Projects.Remove(project);

        return NoContent();
    }
}
