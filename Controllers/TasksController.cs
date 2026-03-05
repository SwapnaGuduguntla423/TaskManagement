using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagement.DTO;
using TaskManagement.Models;
using TaskManagement.Services;

namespace TaskManagement.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;
        private readonly ILogger<TasksController> _logger;

        public TasksController(
            ITaskService service,
            ILogger<TasksController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all tasks");

            var tasks = await _service.GetAllAsync();

            var result = tasks.Select(t => new TaskReadDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                CreatedByUserId = t.CreatedByUserId,
                AssignedToUserId = t.AssignedToUserId,
                CreatedAt = t.CreatedAt
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _service.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            var result = new TaskReadDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                CreatedByUserId = task.CreatedByUserId,
                AssignedToUserId = task.AssignedToUserId,
                CreatedAt = task.CreatedAt
            };

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(TaskCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = "Pending",
                CreatedByUserId = userId,
                AssignedToUserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _service.CreateAsync(task);

            return Ok(new TaskReadDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                Status = created.Status,
                CreatedByUserId = created.CreatedByUserId,
                AssignedToUserId = created.AssignedToUserId,
                CreatedAt = created.CreatedAt
            });
        }

        // ✅ SEARCH
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? status,
            [FromQuery] string? title)
        {
            var tasks = await _service.SearchAsync(status, title);

            var result = tasks.Select(t => new TaskReadDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                CreatedByUserId = t.CreatedByUserId,
                AssignedToUserId = t.AssignedToUserId,
                CreatedAt = t.CreatedAt
            });

            return Ok(result);
        }

        [HttpGet("sorted")]
        public async Task<IActionResult> GetSorted(
            string sortBy = "createdAt",
            bool desc = true)
        {
            var result = await _service.GetSortedAsync(sortBy, desc);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            var task = new TaskItem
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                AssignedToUserId = dto.AssignedToUserId
            };

            var updated = await _service.UpdateAsync(task);

            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
