using TaskEntity = TasksCreation.Domain.Entities.Task;
using System.Collections.Generic;

namespace TasksCreation.Application.Interfaces
{
    public interface ITaskRepository
    {
        void Add(TaskEntity task);

        List<TaskEntity> GetAll();

        TaskEntity? GetById(int id);
    }
}
