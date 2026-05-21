using AlNoor.Api.Data;
using AlNoor.Api.Dtos;
using AlNoor.Api.Models;
using AlNoor.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlNoor.Api.Controllers;

/// <summary>الاشتراك: تفعيل الكود ومعرفة الحالة الحالية</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student")]
public class SubscriptionsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly RealtimeNotifier _rt;

    public SubscriptionsController(AppDbContext db, RealtimeNotifier rt)
    {
        _db = db;
        _rt = rt;
    }

    /// <summary>تفعيل كود الاشتراك (يفتح قسم المحاضرات)</summary>
    [HttpPost("activate")]
    public async Task<ActionResult<SubscriptionStatusDto>> Activate(ActivateCodeDto dto)
    {
        var studentId = this.GetUserId();
        var code = await _db.ActivationCodes.Include(c => c.Package)
            .FirstOrDefaultAsync(c => c.Code == dto.Code.Trim());

        if (code is null)
            return BadRequest(new { message = "الكود غير صالح أو الاشتراك غير مفعل" });
        if (code.IsUsed)
            return BadRequest(new { message = "هذا الكود مستخدم مسبقاً" });
        if (code.ExpiresAt is not null && code.ExpiresAt < DateTime.UtcNow)
            return BadRequest(new { message = "انتهت صلاحية هذا الكود" });
        if (code.StudentId is not null && code.StudentId != studentId)
            return BadRequest(new { message = "هذا الكود مخصص لطالب آخر" });

        // تفعيل الكود وإنشاء اشتراك
        code.IsUsed = true;
        code.StudentId = studentId;
        code.ActivatedAt = DateTime.UtcNow;

        var sub = new StudentSubscription
        {
            StudentId = studentId,
            PackageId = code.PackageId,
            ActivationCodeId = code.Id,
            StartAt = DateTime.UtcNow,
            EndAt = DateTime.UtcNow.AddDays(code.DurationDays),
            IsActive = true
        };
        _db.StudentSubscriptions.Add(sub);
        await _db.SaveChangesAsync();

        var status = await BuildStatusAsync(studentId);
        await _rt.SubscriptionUpdatedAsync(studentId, status);
        await _rt.NotifyStudentAsync(studentId, "تم تفعيل اشتراكك",
            $"تم تفعيل اشتراك {code.Package?.Name} بنجاح. أصبح بإمكانك مشاهدة المحاضرات.",
            NotificationType.Subscription);

        return Ok(status);
    }

    /// <summary>حالة اشتراك الطالب الحالية</summary>
    [HttpGet("status")]
    public async Task<ActionResult<SubscriptionStatusDto>> Status() =>
        Ok(await BuildStatusAsync(this.GetUserId()));

    private async Task<SubscriptionStatusDto> BuildStatusAsync(int studentId)
    {
        var now = DateTime.UtcNow;
        var sub = await _db.StudentSubscriptions.Include(s => s.Package)
            .Where(s => s.StudentId == studentId && s.IsActive && s.EndAt > now)
            .OrderByDescending(s => s.EndAt)
            .FirstOrDefaultAsync();

        if (sub is null)
            return new SubscriptionStatusDto(false, null, null, null, 0);

        var days = Math.Max(0, (int)Math.Ceiling((sub.EndAt - now).TotalDays));
        return new SubscriptionStatusDto(true, sub.PackageId, sub.Package?.Name, sub.EndAt, days);
    }
}
