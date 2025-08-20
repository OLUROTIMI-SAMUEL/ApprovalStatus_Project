using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskProject.DTO;
using TaskProject.Infrastructure;
using TaskProject.Models;
using TaskProject.Services;

namespace TaskProject.Controllers

{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _repo;
        private readonly IMapper _mapper;

        public TasksController(ITaskRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpPost]
        public IActionResult CreateTask([FromBody] CreateTaskDto dto)
        {
            if (!_repo.UserExists(dto.AssignedToUserId))
                return BadRequest("Assigned user does not exist.");

            var task = _mapper.Map<TaskItem>(dto);
            task.CreatedAt = DateTime.UtcNow;
            _repo.Add(task);
            _repo.Save();

            return Ok(_mapper.Map<TaskResponseDto>(task));
        }
        
        [HttpGet]
        public IActionResult GetAll([FromQuery] PaginationParams pagination)
        {
            var tasks = _repo.GetPaginated(pagination.PageNumber, pagination.PageSize);
            return Ok(_mapper.Map<List<TaskResponseDto>>(tasks));
        }


        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var task = _repo.GetById(id);
            if (task == null) return NotFound();
            return Ok(_mapper.Map<TaskResponseDto>(task));
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] UpdateTaskDto dto)
        {
            var task = _repo.GetById(id);
            if (task == null) return NotFound();

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.DueDate = dto.DueDate;
            
            if (task.Status != dto.Status)
            {
                task.CompletedAt = dto.Status == TaskState.Completed
                    ? DateTime.UtcNow
                    : null;
            }

            task.Status = dto.Status;

            _repo.Update(task);
            _repo.Save();

            return Ok(_mapper.Map<TaskResponseDto>(task));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var task = _repo.GetById(id);
            if (task == null) return NotFound();

            _repo.Delete(task);
            _repo.Save();

            return NoContent();
        }
       
        [HttpGet("filter")]
        public IActionResult GetByStatus([FromQuery] TaskState status, [FromQuery] PaginationParams pagination)
        {
            var tasks = _repo.GetByStatusPaginated(status, pagination.PageNumber, pagination.PageSize);
            return Ok(_mapper.Map<List<TaskResponseDto>>(tasks));
        }

        
        [HttpGet("sort")]
        public IActionResult GetSortedTasks([FromQuery] PaginationParams pagination,[FromQuery] string sortBy = "duedate",
         [FromQuery] string order = "asc")
        {
            var tasks = _repo.GetSortedPaginated(sortBy, order, pagination.PageNumber, pagination.PageSize);
            return Ok(_mapper.Map<List<TaskResponseDto>>(tasks));
        }



        [HttpGet("report")]
        [Authorize(Roles = "Manager")]
        public IActionResult GetTaskReport()
        {
            return Ok(new
            {
                TotalTasks = _repo.Count(),
                Completed = _repo.CountByStatus(TaskState.Completed),
                InProgress = _repo.CountByStatus(TaskState.InProgress),
                Pending = _repo.CountByStatus(TaskState.Pending)
            });
        }
    }
}