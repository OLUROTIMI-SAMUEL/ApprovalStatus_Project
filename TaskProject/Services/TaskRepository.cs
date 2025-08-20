using TaskProject.Infrastructure;
using TaskProject.Models;

namespace TaskProject.Services
{
    public class TaskRepository : ITaskRepository
    {

        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public TaskItem GetById(Guid id) => _context.Tasks.FirstOrDefault(t => t.Id == id);
        // public IEnumerable<TaskItem> GetAll() => _context.Tasks.ToList();
        //  public IEnumerable<TaskItem> GetByStatus(TaskState status) => _context.Tasks.Where(t => t.Status == status).ToList();
        /*
          public IEnumerable<TaskItem> GetSorted(string sortBy, string order)
          {
              var query = _context.Tasks.AsQueryable();
              sortBy = sortBy.ToLower();
              order = order.ToLower();

              switch (sortBy)
              {
                  case "status":
                      query = order == "desc" ? query.OrderByDescending(t => t.Status) : query.OrderBy(t => t.Status);
                      break;
                  case "title":
                      query = order == "desc" ? query.OrderByDescending(t => t.Title) : query.OrderBy(t => t.Title);
                      break;
                  default:
                      query = order == "desc" ? query.OrderByDescending(t => t.DueDate) : query.OrderBy(t => t.DueDate);
                      break;
              }

              return query.ToList();
          }
          */
        //
        //
        public IEnumerable<TaskItem> GetPaginated(int pageNumber, int pageSize) =>
    _context.Tasks
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToList();

        public IEnumerable<TaskItem> GetByStatusPaginated(TaskState status, int pageNumber, int pageSize) =>
            _context.Tasks
                .Where(t => t.Status == status)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

        public IEnumerable<TaskItem> GetSortedPaginated(string sortBy, string order, int pageNumber, int pageSize)
        {
            var query = _context.Tasks.AsQueryable();

            sortBy = sortBy.ToLower();
            order = order.ToLower();

            query = sortBy switch
            {
                "status" => order == "desc" ? query.OrderByDescending(t => t.Status) : query.OrderBy(t => t.Status),
                "title" => order == "desc" ? query.OrderByDescending(t => t.Title) : query.OrderBy(t => t.Title),
                _ => order == "desc" ? query.OrderByDescending(t => t.DueDate) : query.OrderBy(t => t.DueDate),
            };

            return query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        //
        //
        public void Add(TaskItem task) => _context.Tasks.Add(task);
        public void Update(TaskItem task) => _context.Tasks.Update(task);
        public void Delete(TaskItem task) => _context.Tasks.Remove(task);
        public int Count() => _context.Tasks.Count();
        public int CountByStatus(TaskState status) => _context.Tasks.Count(t => t.Status == status);
        public bool UserExists(Guid userId) => _context.Users.Any(u => u.Id == userId);
        public void Save() => _context.SaveChanges();

    }
}
