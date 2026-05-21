using AlNoor.Api.Data;
using AlNoor.Api.Dtos;
using AlNoor.Api.Models;
using AlNoor.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlNoor.Api.Controllers;

/// <summary>الدفع: إنشاء طلب اشتراك ورفع صورة الوصل، ومتابعة الحالة</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student")]
public class PaymentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly RealtimeNotifier _rt;

    public PaymentsController(AppDbContext db, RealtimeNotifier rt)
    {
        _db = db;
        _rt = rt;
    }

    /// <summary>إنشاء طلب دفع لباقة (الاشتراك للمرحلة كاملة فقط)</summary>
    [HttpPost]
    public async Task<ActionResult<PaymentDto>> Create(CreatePaymentDto dto)
    {
        var studentId = this.GetUserId();
        var pkg = await _db.Packages.FindAsync(dto.PackageId);
        if (pkg is null || !pkg.IsActive)
            return BadRequest(new { message = "الباقة غير متوفرة" });

        var payment = new Payment
        {
            StudentId = studentId,
            PackageId = dto.PackageId,
            Method = dto.Method,
            Status = PaymentStatus.Pending
        };
        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        await _db.Entry(payment).Reference(p => p.Student).LoadAsync();
        await _db.Entry(payment).Reference(p => p.Package).LoadAsync();

        // إعلام الإدارة لحظياً بوجود طلب جديد
        await _rt.NotifyAdminsAsync("NewPayment", payment.ToDto());

        return Ok(payment.ToDto());
    }

    /// <summary>رفع صورة الوصل لطلب دفع</summary>
    [HttpPost("{id:int}/receipt")]
    public async Task<ActionResult<PaymentDto>> UploadReceipt(int id, [FromBody] ReceiptUrlDto body)
    {
        var studentId = this.GetUserId();
        var payment = await _db.Payments.Include(p => p.Student).Include(p => p.Package)
            .FirstOrDefaultAsync(p => p.Id == id && p.StudentId == studentId);
        if (payment is null) return NotFound();

        payment.ReceiptImageUrl = body.Url;
        payment.Status = PaymentStatus.Pending;
        await _db.SaveChangesAsync();

        await _rt.NotifyAdminsAsync("NewPayment", payment.ToDto());
        return Ok(payment.ToDto());
    }

    /// <summary>طلبات الدفع الخاصة بالطالب</summary>
    [HttpGet("mine")]
    public async Task<IEnumerable<PaymentDto>> Mine()
    {
        var studentId = this.GetUserId();
        var list = await _db.Payments.Include(p => p.Student).Include(p => p.Package)
            .Where(p => p.StudentId == studentId)
            .OrderByDescending(p => p.CreatedAt).ToListAsync();
        return list.Select(p => p.ToDto());
    }
}

public record ReceiptUrlDto(string Url);
