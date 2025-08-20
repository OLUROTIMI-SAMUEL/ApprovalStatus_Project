using TaskProject.Models;

namespace TaskProject.Services
{
    public interface ITaskRepository
    {

        TaskItem GetById(Guid id);
        // IEnumerable<TaskItem> GetAll();
        // IEnumerable<TaskItem> GetByStatus(TaskState status);
        // IEnumerable<TaskItem> GetSorted(string sortBy, string order);

        IEnumerable<TaskItem> GetPaginated(int pageNumber, int pageSize);
        IEnumerable<TaskItem> GetByStatusPaginated(TaskState status, int pageNumber, int pageSize);
        IEnumerable<TaskItem> GetSortedPaginated(string sortBy, string order, int pageNumber, int pageSize);

        void Add(TaskItem task);
        void Update(TaskItem task);
        void Delete(TaskItem task);
        int Count();
        int CountByStatus(TaskState status);
        bool UserExists(Guid userId);
        void Save();
    }
}
