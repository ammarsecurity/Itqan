using AlNoor.Api.Data;
using AlNoor.Api.Dtos;
using AlNoor.Api.Models;
using AlNoor.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlNoor.Api.Controllers;

/// <summary>قسم المحاضرات: متاح فقط لمن لديه اشتراك مفعّل</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student")]
public class LecturesController : ControllerBase
{
    private readonly AppDbContext _db;
    public LecturesController(AppDbContext db) => _db = db;

    /// <summary>محاضرات المرحلة المشترك بها الطالب</summary>
    [HttpGet]
    public async Task<ActionResult> Get()
    {
        var studentId = this.GetUserId();
        var now = DateTime.UtcNow;
        var sub = await _db.StudentSubscriptions.Include(s => s.Package)
            .Where(s => s.StudentId == studentId && s.IsActive && s.EndAt > now)
            .OrderByDescending(s => s.EndAt)
            .FirstOrDefaultAsync();

        if (sub is null || sub.Package is null)
            return StatusCode(403, new { message = "الكود غير صالح أو الاشتراك غير مفعل" });

        var grade = sub.Package.Grade;
        var lectures = await _db.Lectures.Include(l => l.Subject)
            .Where(l => l.Grade == grade)
            .OrderBy(l => l.SubjectId).ThenBy(l => l.OrderIndex)
            .ToListAsync();

        var booklets = await _db.Booklets.Where(b => b.Grade == grade).ToListAsync();

        // مجمّعة حسب المادة
        var subjects = lectures
            .GroupBy(l => new { l.SubjectId, Name = l.Subject?.Name ?? "" })
            .Select(g => new
            {
                subjectId = g.Key.SubjectId,
                subjectName = g.Key.Name,
                lectures = g.Select(l => l.ToDto())
            });

        return Ok(new
        {
            packageName = sub.Package.Name,
            gradeName = GradeNames.Arabic(grade),
            subjects,
            booklets = booklets.Select(b => b.ToDto())
        });
    }
}
