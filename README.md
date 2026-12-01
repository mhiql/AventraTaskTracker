# Aventra Task Tracker API

A simple RESTful Task Tracker API developed as part of the Junior Full Stack Developer Take-Home Assignment for Aventra Group Malaysia.

The application allows users to manage projects and their associated tasks through HTTP API endpoints.

## Technologies Used

- **Framework:** ASP.NET Core Web API (.NET 8)
- **Language:** C#
- **API Documentation:** Swagger / OpenAPI
- **Data Storage:** In-memory C# Lists
- **Development Environment:** Visual Studio Code / Visual Studio

## Features

### Project Management
- Retrieve all projects.
- Retrieve a project by its ID.
- Create a new project.
- Update an existing project.
- Delete a project.

### Task Management
- Retrieve all tasks belonging to a project.
- Retrieve a task by its ID.
- Create a new task under a project.
- Update an existing task.
- Delete a task.

### Task Status

Each task supports three statuses:

| Status | Value | Description |
|---|---:|---|
| Todo | 0 | Task has not started |
| InProgress | 1 | Task is currently in progress |
| Done | 2 | Task has been completed |

## Project Structure

```text
AventraTaskTracker/
│
├── global.json
├── AventraTaskTracker.sln
├── README.md
│
├── src/
│   └── AventraTaskTracker.Api/
│       ├── Controllers/
│       │   ├── ProjectsController.cs
│       │   └── TasksController.cs
│       │
│       ├── Models/
│       │   ├── Project.cs
│       │   ├── TaskItem.cs
│       │   └── TaskStatus.cs
│       │
│       ├── Data/
│       │   └── InMemoryDataStore.cs
│       │
│       ├── Program.cs
│       ├── appsettings.json
│       └── AventraTaskTracker.Api.csproj
│
└── docs/
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- Visual Studio Code or Visual Studio (recommended)

### 1. Clone the repository

```bash
git clone https://github.com/mhiql/AventraTaskTracker.git
```

### 2. Navigate to the project directory

```bash
cd AventraTaskTracker
```

### 3. Restore dependencies

```bash
dotnet restore
```

### 4. Build the application

```bash
dotnet build
```

### 5. Run the API

```bash
dotnet run --project src/AventraTaskTracker.Api
```

### 6. Open Swagger

Once the application is running, open the Swagger UI using the local URL displayed in the terminal.

For example:

```text
http://localhost:5274/swagger
```

Swagger allows you to explore and test all available API endpoints.

## API Endpoints

Base URL: `/api`

### Projects

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/projects` | Retrieve all projects |
| GET | `/api/projects/{id}` | Retrieve a project by ID |
| POST | `/api/projects` | Create a new project |
| PUT | `/api/projects/{id}` | Update a project |
| DELETE | `/api/projects/{id}` | Delete a project |

### Tasks

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/projects/{projectId}/tasks` | Retrieve tasks belonging to a project |
| GET | `/api/tasks/{id}` | Retrieve a task by ID |
| POST | `/api/projects/{projectId}/tasks` | Create a task under a project |
| PUT | `/api/tasks/{id}` | Update a task |
| DELETE | `/api/tasks/{id}` | Delete a task |

## Example API Requests

### Create a Project

**POST** `/api/projects`

Request body:

```json
{
  "name": "E-Commerce Platform",
  "description": "Develop an online shopping platform."
}
```

### Create a Task

**POST** `/api/projects/1/tasks`

Request body:

```json
{
  "title": "Implement responsive design",
  "description": "Make the website responsive on mobile devices.",
  "status": 0,
  "dueDate": "2026-12-15T00:00:00"
}
```

### Update a Task

**PUT** `/api/tasks/1`

Request body:

```json
{
  "title": "Create updated wireframes",
  "description": "Update the website wireframes.",
  "status": 1,
  "dueDate": "2026-12-20T00:00:00"
}
```

## Sample Data

The application starts with:

- 2 sample projects.
- 4 sample tasks.
- Each task is associated with a project.

The sample data is defined in `InMemoryDataStore.cs`.

## Data Storage

This application uses in-memory storage through hard-coded C# Lists.

No external database is required.

**Note:** All changes made through the API are temporary and will be lost when the application restarts.

## HTTP Response Codes

| Status Code | Description |
|---|---|
| 200 | OK |
| 201 | Created |
| 204 | No Content |
| 400 | Bad Request |
| 404 | Not Found |

## Assignment Completion

The following requirements have been implemented:

- [x] .NET 8 Web API with Swagger.
- [x] In-memory hard-coded sample data.
- [x] At least 2 sample projects.
- [x] At least 4 sample tasks.
- [x] Project CRUD operations.
- [x] Task CRUD operations.
- [x] README documentation.

## Author

Developed as a Junior Full Stack Developer take-home assignment for Aventra Group Malaysia.