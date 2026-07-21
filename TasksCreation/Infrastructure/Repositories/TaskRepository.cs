using TasksCreation.Application.Interfaces;
using TaskEntity = TasksCreation.Domain.Entities.Task;
using System.Collections.Generic;

namespace TasksCreation.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private static readonly List<TaskEntity> tasks = [];

        public void Add(TaskEntity task)
        {
            tasks.Add(task);
        }

        public List<TaskEntity> GetAll()
        {
            return tasks;
        }

        public TaskEntity? GetById(int id)
        {
            return tasks.Find(t => t.Id == id);
        }
    }
}
