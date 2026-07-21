using System.Collections.Generic;
using System.Linq;

namespace TasksCreation.Domain.Entities
{
    public class Task(int id, string title, string description)
    {
        public int Id { get; set; } = id;
        public string Title { get; set; } = title;
        public string? Description { get; set; } = description;
        public bool Completed { get; set; } = false;
        public List<SubTask> SubTasks { get; set; } = [];
        public bool CanBeCompleted()
        {
            return SubTasks.All(subTask => subTask.Completed);
        }
        public void MarkComplete()
        {
            Completed = true;
        }

        public void MarkIncomplete()
        {
            Completed = false;
        }
    }
}
