using TasksCreation.Domain.Entities;
using TaskEntity = TasksCreation.Domain.Entities.Task;
namespace TasksCreation.Application.Services
{
    public class SubTaskService
    {
        public SubTask CreateSubTask
        (
            string Title, 
            string Description,
            TaskEntity task
        )
        {
            int id = task.SubTasks.Count;
            SubTask subTask = new(id, Title, Description);
            task.SubTasks.Add( subTask );
            return subTask;
        }

        public Domain.Entities.SubTask? GetSubTaskById(TaskEntity task, int id)
        {
            return task.SubTasks.FirstOrDefault(st => st.Id == id);
        }

        public string CompleteSubTask(SubTask subTask)
        {
            subTask.MarkComplete();
            return $"SubTask {subTask.Id} marked complete";
        }
        public string UncompleteSubTask(SubTask subTask)
        {
            subTask.MarkIncomplete();
            return $"SubTask {subTask.Id} marked incomplete";
        }
    }
}
