using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManagement.DbContexts;
using TaskManagement.Dtos.Tasks;
using TaskEntity = TaskManagement.Models.Task;

namespace TaskManagement.Controllers
{
    [Authorize]
    [Route("api/tasks")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly TaskManagementContext _dbContext;

        public TasksController(TaskManagementContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("GetByCriteria")]
        public async Task<ActionResult<List<TaskDto>>> GetByCriteria(
            [FromQuery] TaskCriteriaRequestDto request)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var query = _dbContext.Tasks.AsNoTracking().Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(request.Title))
                query = query.Where(t => t.Title.Contains(request.Title));

            if (request.StatusId.HasValue)
                query = query.Where(t => t.StatusId == request.StatusId.Value);

            var tasks = await query
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    FromDate = t.FromDate,
                    ToDate = t.ToDate,
                    StatusId = t.StatusId,
                    StatusName = t.Status.Name,
                    UserId = t.UserId
                })
                .ToListAsync();

            return Ok(tasks);
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<TaskDto>> GetById([FromRoute] TaskIdRequestDto request)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var task = await _dbContext.Tasks
                .AsNoTracking()
                .Include(t => t.Status)
                .FirstOrDefaultAsync(t => t.Id == request.Id);

            if (task == null)
                return NotFound("Task not found.");

            if (task.UserId != userId)
                return BadRequest("This task belongs to another user.");

            return Ok(new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                FromDate = task.FromDate,
                ToDate = task.ToDate,
                StatusId = task.StatusId,
                StatusName = task.Status.Name,
                UserId = task.UserId
            });
        }

        [HttpPost("Add")]
        public async Task<ActionResult<TaskDto>> Add([FromBody] AddTaskDto dto)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            if (dto.FromDate > dto.ToDate)
                return BadRequest("FromDate must be less than or equal to ToDate.");

            var status = await _dbContext.Lookups
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == dto.StatusId && l.MajorCode == 1 && l.MinorCode != 0);

            if (status == null)
                return BadRequest("Invalid StatusId.");

            var task = new TaskEntity
            {
                Title = dto.Title,
                Description = dto.Description,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,
                StatusId = dto.StatusId,
                UserId = userId
            };

            _dbContext.Tasks.Add(task);
            await _dbContext.SaveChangesAsync();

            return Ok(new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                FromDate = task.FromDate,
                ToDate = task.ToDate,
                StatusId = task.StatusId,
                StatusName = status.Name,
                UserId = task.UserId
            });
        }

        [HttpPut("Update")]
        public async Task<ActionResult<TaskDto>> Update([FromBody] UpdateTaskDto dto)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var task = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == dto.Id);

            if (task == null)
                return NotFound("Task not found.");

            if (task.UserId != userId)
                return BadRequest("This task belongs to another user.");

            if (dto.FromDate > dto.ToDate)
                return BadRequest("FromDate must be less than or equal to ToDate.");

            var status = await _dbContext.Lookups
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == dto.StatusId && l.MajorCode == 1 && l.MinorCode != 0);

            if (status == null)
                return BadRequest("Invalid StatusId.");

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.FromDate = dto.FromDate;
            task.ToDate = dto.ToDate;
            task.StatusId = dto.StatusId;

            await _dbContext.SaveChangesAsync();

            return Ok(new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                FromDate = task.FromDate,
                ToDate = task.ToDate,
                StatusId = task.StatusId,
                StatusName = status.Name,
                UserId = task.UserId
            });
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete([FromRoute] TaskIdRequestDto request)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var task = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == request.Id);

            if (task == null)
                return NotFound("Task not found.");

            if (task.UserId != userId)
                return BadRequest("This task belongs to another user.");

            _dbContext.Tasks.Remove(task);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        private bool TryGetUserId(out long userId)
        {
            var value = User.FindFirstValue("UserId")
                        ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

            return long.TryParse(value, out userId);
        }
    }
}
