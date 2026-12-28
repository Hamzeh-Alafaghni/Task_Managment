using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Data;
using TaskManagementApi.DTOs.Tasks;

namespace TaskManagementApi.Controllers;

[Authorize]
[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;

    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("GetByCriteria")]
    public async Task<ActionResult<List<TaskResponseDto>>> GetByCriteria(
        [FromQuery] TaskCriteriaRequestDto request)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var query = _context.Tasks.AsNoTracking().Where(t => t.UserId == userId);

        if (!string.IsNullOrWhiteSpace(request.Title))
            query = query.Where(t => t.Title.Contains(request.Title));

        if (request.StatusId.HasValue)
            query = query.Where(t => t.StatusId == request.StatusId.Value);

        var tasks = await query
            .Select(t => new TaskResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                FromDate = t.FromDate,
                ToDate = t.ToDate,
                StatusId = t.StatusId,
                StatusName = t.Status.Name
            })
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult<TaskResponseDto>> GetById(
        [FromRoute] TaskIdRequestDto request)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var task = await _context.Tasks
            .AsNoTracking()
            .Include(t => t.Status)
            .FirstOrDefaultAsync(t => t.Id == request.Id);

        if (task == null)
            return NotFound();

        if (task.UserId != userId)
            return BadRequest("This task belongs to another user.");

        return Ok(new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            FromDate = task.FromDate,
            ToDate = task.ToDate,
            StatusId = task.StatusId,
            StatusName = task.Status.Name
        });
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete([FromRoute] TaskIdRequestDto request)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == request.Id);

        if (task == null)
            return NotFound();

        if (task.UserId != userId)
            return BadRequest("This task belongs to another user.");

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // The user id comes only from the JWT, never from the request.
    private bool TryGetUserId(out long userId)
    {
        var value = User.FindFirstValue("UserId")
                    ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        return long.TryParse(value, out userId);
    }
}
