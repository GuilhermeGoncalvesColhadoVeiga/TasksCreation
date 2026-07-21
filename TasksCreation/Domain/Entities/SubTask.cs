namespace TasksCreation.Domain.Entities
{
    public class SubTask (int id, string title, string description)
    {
        public int Id { get; set; } = id;
        public string Title { get; set; } = title;
        public string Description { get; set; } = description;
        public bool Completed { get; set; } = false;
        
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
