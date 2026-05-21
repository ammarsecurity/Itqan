using AlNoor.Api.Data;
using AlNoor.Api.Dtos;
using AlNoor.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlNoor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student")]
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public NotificationsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IEnumerable<NotificationDto>> Get()
    {
        var studentId = this.GetUserId();
        var list = await _db.Notifications.Where(n => n.StudentId == studentId)
            .OrderByDescending(n => n.CreatedAt).Take(100).ToListAsync();
        return list.Select(n => n.ToDto());
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> UnreadCount()
    {
        var studentId = this.GetUserId();
        var count = await _db.Notifications.CountAsync(n => n.StudentId == studentId && !n.IsRead);
        return Ok(new { count });
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> ReadAll()
    {
        var studentId = this.GetUserId();
        await _db.Notifications.Where(n => n.StudentId == studentId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        return Ok();
    }
}
