using TaskProject.Models;

namespace TaskProject.DTO
{
    public class UpdateTaskDto
    {

        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        //  public TaskStatus Status { get; set; }

        public TaskState Status { get; set; }
    }
}
