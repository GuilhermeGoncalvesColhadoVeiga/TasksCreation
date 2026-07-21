using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TasksCreation.Application.DTOs;
using TasksCreation.Domain.Entities;
using TasksCreation.Infrastructure.Repositories;
using TaskEntity = TasksCreation.Domain.Entities.Task;

namespace TasksCreation.Application.Services;

public class TaskService
{
    private static int count = 0;
    private readonly Application.Interfaces.ITaskRepository _taskRepository;

    public TaskService(Application.Interfaces.ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public TaskEntity CreateTask(CreateTaskRequest request)
    {
        TaskEntity task = new(count, request.Title, request.Description);

        _taskRepository.Add(task);

        count++;

        return task;
    }
    public List<Domain.Entities.Task> GetTasks() => _taskRepository.GetAll();

    public Domain.Entities.Task? GetTaskById(int id) => _taskRepository.GetById(id);

    public string CompleteTask(TaskEntity task)
    {
        if (task.CanBeCompleted())
        {
            task.MarkComplete();
            return $"Task {task.Id} marked complete";
        }
        else
        {
            return $"Task {task.Id} cannot be marked complete because it has incomplete subtasks";
        }
    }
    public string UncompleteTask(TaskEntity task)
    {
        task.MarkIncomplete();
        return $"Task {task.Id} marked incomplete";
    }
}
