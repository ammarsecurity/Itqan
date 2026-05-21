using AlNoor.Api.Data;
using AlNoor.Api.Dtos;
using AlNoor.Api.Models;
using AlNoor.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlNoor.Api.Controllers;

/// <summary>الدردشة المباشرة بين الطالب والإدارة (لحظية عبر SignalR)</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly RealtimeNotifier _rt;

    public ChatController(AppDbContext db, RealtimeNotifier rt)
    {
        _db = db;
        _rt = rt;
    }

    /// <summary>إرسال رسالة. الطالب يرسل لمحادثته، والإدارة ترسل لطالب محدد (studentId)</summary>
    [HttpPost("send")]
    public async Task<ActionResult<ChatMessageDto>> Send(SendMessageDto dto)
    {
        var role = this.GetRole();
        int studentId;
        SenderRole sender;

        if (role == "Admin")
        {
            if (dto.StudentId is null) return BadRequest(new { message = "يجب تحديد الطالب" });
            studentId = dto.StudentId.Value;
            sender = SenderRole.Admin;
        }
        else
        {
            studentId = this.GetUserId();
            sender = SenderRole.Student;
        }

        if (!await _db.Students.AnyAsync(s => s.Id == studentId))
            return NotFound(new { message = "الطالب غير موجود" });

        var msg = new ChatMessage
        {
            StudentId = studentId,
            SenderRole = sender,
            Content = dto.Content.Trim()
        };
        _db.ChatMessages.Add(msg);
        await _db.SaveChangesAsync();

        await _rt.BroadcastMessageAsync(msg);

        // إشعار الطالب عند رد الإدارة
        if (sender == SenderRole.Admin)
            await _rt.NotifyStudentAsync(studentId, "رسالة جديدة من الإدارة", dto.Content.Trim(), NotificationType.General);

        return Ok(msg.ToDto());
    }

    /// <summary>سجل محادثة الطالب الحالي</summary>
    [Authorize(Roles = "Student")]
    [HttpGet("history")]
    public async Task<IEnumerable<ChatMessageDto>> History()
    {
        var studentId = this.GetUserId();
        var list = await _db.ChatMessages.Where(m => m.StudentId == studentId)
            .OrderBy(m => m.CreatedAt).ToListAsync();
        return list.Select(m => m.ToDto());
    }

    /// <summary>سجل محادثة طالب محدد (للإدارة)</summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("history/{studentId:int}")]
    public async Task<IEnumerable<ChatMessageDto>> HistoryForStudent(int studentId)
    {
        var list = await _db.ChatMessages.Where(m => m.StudentId == studentId)
            .OrderBy(m => m.CreatedAt).ToListAsync();
        return list.Select(m => m.ToDto());
    }

    /// <summary>قائمة المحادثات (للإدارة): آخر رسالة لكل طالب</summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("conversations")]
    public async Task<IActionResult> Conversations()
    {
        // نجلب الرسائل ثم نجمّعها في الذاكرة لتفادي قيود ترجمة GroupBy إلى SQL
        var msgs = await _db.ChatMessages
            .Select(m => new { m.StudentId, m.Content, m.CreatedAt, m.SenderRole, m.IsRead })
            .ToListAsync();

        var convos = msgs
            .GroupBy(m => m.StudentId)
            .Select(g =>
            {
                var last = g.OrderByDescending(m => m.CreatedAt).First();
                return new
                {
                    studentId = g.Key,
                    lastMessage = last.Content,
                    lastAt = last.CreatedAt,
                    unread = g.Count(m => m.SenderRole == SenderRole.Student && !m.IsRead)
                };
            })
            .OrderByDescending(c => c.lastAt)
            .ToList();

        var ids = convos.Select(c => c.studentId).ToList();
        var students = await _db.Students.Where(s => ids.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => new { s.FullName, s.Phone });

        return Ok(convos.Select(c => new
        {
            c.studentId,
            studentName = students.TryGetValue(c.studentId, out var s) ? s.FullName : "",
            studentPhone = students.TryGetValue(c.studentId, out var s2) ? s2.Phone : "",
            c.lastMessage, c.lastAt, c.unread
        }));
    }
}
