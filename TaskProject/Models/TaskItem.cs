namespace TaskProject.Models
{
    public class TaskItem
    {

        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public TaskState Status { get; set; } = TaskState.Pending;

        // Foreign Key
        public Guid AssignedToUserId { get; set; }
        public User AssignedToUser { get; set; }


    }
}
