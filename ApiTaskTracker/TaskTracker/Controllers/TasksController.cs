namespace TaskTracker.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System.Globalization;
    using TaskTracker.Data;
    using TaskTracker.Models;

    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly TaskDbContext _db;

        public TasksController(TaskDbContext db)
        {
            _db = db;
        }

        // GET /api/tasks?q=&sort=dueDate:asc
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? q, [FromQuery] string? sort)
        {
            var query = _db.Tasks.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var lower = q.ToLowerInvariant();
                query = query.Where(t => (t.Title ?? string.Empty).ToLower().Contains(lower)
                                      || (t.Description ?? string.Empty).ToLower().Contains(lower));
            }

            string sortField = "dueDate";
            string sortDir = "asc";

            if (!string.IsNullOrWhiteSpace(sort))
            {
                var parts = sort.Split(':', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2)
                {
                    sortField = parts[0];
                    sortDir = parts[1].ToLowerInvariant();
                }
            }

            query = (sortField, sortDir) switch
            {
                ("title", "asc") => query.OrderBy(t => t.Title),
                ("title", "desc") => query.OrderByDescending(t => t.Title),
                ("description", "asc") => query.OrderBy(t => t.Description),
                ("description", "desc") => query.OrderByDescending(t => t.Description),
                ("dueDate", "asc") => query.OrderBy(t => t.DueDate),
                ("dueDate", "desc") => query.OrderByDescending(t => t.DueDate),
                _ => query.OrderBy(t => t.DueDate)
            };

            var list = await query.ToListAsync();
            return Ok(list.Select(FormatDates));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _db.Tasks.FindAsync(id);
            if (item == null) return NotFound(CreateProblem("https://example.com/problems/not-found", "Task not found", 404, $"Task with id {id} was not found."));
            return Ok(FormatDates(item));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TaskCreateDto dto)
        {
            if (dto == null) return BadRequest(CreateProblem("https://example.com/problems/invalid-body", "Invalid request body", 400, "Request body was empty or invalid."));

            var validation = ValidateDto(dto);
            if (validation != null) return validation;

            var now = DateTime.UtcNow;
            var task = new TaskItem
            {
                Title = dto.Title!.Trim(),
                Description = dto.Description,
                Status = dto.Status!.Value,
                Priority = dto.Priority!.Value,
                DueDate = dto.DueDate,
                CreatedAt = now
            };

            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = task.Id }, FormatDates(task));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskUpdateDto dto)
        {
            var existing = await _db.Tasks.FindAsync(id);
            if (existing == null) return NotFound(CreateProblem("https://example.com/problems/not-found", "Task not found", 404, $"Task with id {id} was not found."));

            if (dto == null) return BadRequest(CreateProblem("https://example.com/problems/invalid-body", "Invalid request body", 400, "Request body was empty or invalid."));

            var validation = ValidateDto(dto);
            if (validation != null) return validation;

            existing.Title = dto.Title!.Trim();
            existing.Description = dto.Description;
            existing.Status = dto.Status!.Value;
            existing.Priority = dto.Priority!.Value;
            existing.DueDate = dto.DueDate;

            await _db.SaveChangesAsync();

            return Ok(FormatDates(existing));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Tasks.FindAsync(id);
            if (existing == null) return NotFound(CreateProblem("https://example.com/problems/not-found", "Task not found", 404, $"Task with id {id} was not found."));

            _db.Tasks.Remove(existing);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        private object FormatDates(TaskItem t)
        {
            return new
            {
                t.Id,
                t.Title,
                t.Description,
                t.Status,
                t.Priority,
                DueDate = t.DueDate.HasValue ? t.DueDate.Value.ToUniversalTime().ToString("o") : null,
                CreatedAt = t.CreatedAt.ToUniversalTime().ToString("o")
            };
        }

        private IActionResult? ValidateDto(ITaskDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                var pd = CreateProblem("https://example.com/problems/validation", "Validation error", 400, "Title is required and non‑empty.");
                pd.Extensions.Add("field", "title");
                return BadRequest(pd);
            }

            if (!dto.Status.HasValue || !Enum.IsDefined(typeof(Status), dto.Status.Value))
            {
                var pd = CreateProblem("https://example.com/problems/validation", "Validation error", 400, "Status must be one of: New, InProgress, Done.");
                pd.Extensions.Add("field", "status");
                return BadRequest(pd);
            }

            if (!dto.Priority.HasValue || !Enum.IsDefined(typeof(Priority), dto.Priority.Value))
            {
                var pd = CreateProblem("https://example.com/problems/validation", "Validation error", 400, "Priority must be one of: Low, Medium, High.");
                pd.Extensions.Add("field", "priority");
                return BadRequest(pd);
            }

            return null;
        }

        private ProblemDetails CreateProblem(string type, string title, int status, string detail)
        {
            return new ProblemDetails
            {
                Type = type,
                Title = title,
                Status = status,
                Detail = detail
            };
        }
    }
}
