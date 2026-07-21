# TasksCreation

A simple task management API built with ASP.NET Core Web API and Controllers.

## Technologies

- .NET 10
- ASP.NET Core Web API
- C#
- Controllers

## Features

- List all tasks
- Get a task by ID
- Create a new task
- Create subtasks
- Get a subtask by ID
- Mark subtasks as completed
- Mark tasks as completed

## Endpoints

### Tasks

#### GET /Tasks

Returns all tasks.

#### GET /Tasks/{id}

Returns a specific task by ID.

#### POST /Tasks

Creates a new task.

Parameters:

- `title`
- `description`

### Subtasks

#### GET /Tasks/{id}/subtasks/{subid}

Returns a specific subtask by ID.

#### POST /Tasks/{id}/subtasks

Creates a subtask for an existing task.

Parameters:

- `name`
- `description`

#### PATCH /Tasks/{id}/subtask/{subid}/complete

Marks a subtask as completed.

#### PATCH /Tasks/{id}/complete

Marks a task as completed.

A task can only be completed when all of its subtasks are completed.

## How to Run

Run the following command:

```bash
dotnet run
````

The API will be available at:

```text
https://localhost:7119
```

## Swagger

The API documentation can be accessed through Swagger:

```text
https://localhost:7119/swagger
```

## Note

The data is stored in memory and will be lost when the application is restarted.