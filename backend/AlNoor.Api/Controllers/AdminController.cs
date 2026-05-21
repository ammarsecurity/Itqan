using AlNoor.Api.Data;
using AlNoor.Api.Dtos;
using AlNoor.Api.Models;
using AlNoor.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlNoor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly RealtimeNotifier _rt;

    public AdminController(AppDbContext db, RealtimeNotifier rt)
    {
        _db = db;
        _rt = rt;
    }

    // ============== لوحة المعلومات ==============
    [HttpGet("stats")]
    public async Task<IActionResult> Stats()
    {
        var now = DateTime.UtcNow;
        return Ok(new
        {
            students = await _db.Students.CountAsync(),
            teachers = await _db.Teachers.CountAsync(),
            lectures = await _db.Lectures.CountAsync(),
            booklets = await _db.Booklets.CountAsync(),
            packages = await _db.Packages.CountAsync(),
            activeSubscriptions = await _db.StudentSubscriptions.CountAsync(s => s.IsActive && s.EndAt > now),
            pendingPayments = await _db.Payments.CountAsync(p => p.Status == PaymentStatus.Pending),
            unusedCodes = await _db.ActivationCodes.CountAsync(c => !c.IsUsed)
        });
    }

    // ============== إدارة الطلاب ==============
    [HttpGet("students")]
    public async Task<IEnumerable<StudentDto>> Students([FromQuery] string? q)
    {
        var query = _db.Students.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(s => s.FullName.Contains(q) || s.Phone.Contains(q) || s.SchoolName.Contains(q));
        var list = await query.OrderByDescending(s => s.Id).ToListAsync();
        return list.Select(s => s.ToDto());
    }

    [HttpPost("students")]
    public async Task<ActionResult<StudentDto>> AddStudent(StudentRegisterDto dto)
    {
        if (await _db.Students.AnyAsync(s => s.Phone == dto.Phone.Trim()))
            return Conflict(new { message = "رقم الهاتف مسجّل مسبقاً" });
        var s = new Student
        {
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            Age = dto.Age,
            Grade = dto.Grade,
            SchoolName = dto.SchoolName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };
        _db.Students.Add(s);
        await _db.SaveChangesAsync();
        return Ok(s.ToDto());
    }

    [HttpPut("students/{id:int}")]
    public async Task<ActionResult<StudentDto>> UpdateStudent(int id, StudentRegisterDto dto)
    {
        var s = await _db.Students.FindAsync(id);
        if (s is null) return NotFound();
        s.FullName = dto.FullName.Trim();
        s.Phone = dto.Phone.Trim();
        s.Age = dto.Age;
        s.Grade = dto.Grade;
        s.SchoolName = dto.SchoolName.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Password) && dto.Password.Length >= 4)
            s.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        await _db.SaveChangesAsync();
        return Ok(s.ToDto());
    }

    [HttpPost("students/{id:int}/block")]
    public async Task<IActionResult> ToggleBlock(int id)
    {
        var s = await _db.Students.FindAsync(id);
        if (s is null) return NotFound();
        s.IsBlocked = !s.IsBlocked;
        await _db.SaveChangesAsync();
        return Ok(new { s.Id, s.IsBlocked });
    }

    [HttpDelete("students/{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var s = await _db.Students.FindAsync(id);
        if (s is null) return NotFound();
        _db.Students.Remove(s);
        await _db.SaveChangesAsync();
        return Ok();
    }

    // ============== إدارة الأساتذة ==============
    [HttpPost("teachers")]
    public async Task<ActionResult<TeacherDto>> AddTeacher(TeacherInputDto dto)
    {
        var t = new Teacher { Name = dto.Name.Trim(), Specialization = dto.Specialization.Trim(), ImageUrl = dto.ImageUrl, Bio = dto.Bio };
        _db.Teachers.Add(t);
        await _db.SaveChangesAsync();
        return Ok(t.ToDto());
    }

    [HttpPut("teachers/{id:int}")]
    public async Task<ActionResult<TeacherDto>> UpdateTeacher(int id, TeacherInputDto dto)
    {
        var t = await _db.Teachers.FindAsync(id);
        if (t is null) return NotFound();
        t.Name = dto.Name.Trim();
        t.Specialization = dto.Specialization.Trim();
        t.ImageUrl = dto.ImageUrl;
        t.Bio = dto.Bio;
        await _db.SaveChangesAsync();
        return Ok(t.ToDto());
    }

    [HttpDelete("teachers/{id:int}")]
    public async Task<IActionResult> DeleteTeacher(int id)
    {
        var t = await _db.Teachers.FindAsync(id);
        if (t is null) return NotFound();
        _db.Teachers.Remove(t);
        await _db.SaveChangesAsync();
        return Ok();
    }

    // ============== المواد ==============
    [HttpGet("subjects")]
    public async Task<IActionResult> Subjects()
    {
        var list = await _db.Subjects.Include(s => s.Teacher).OrderBy(s => s.Grade).ToListAsync();
        return Ok(list.Select(s => new
        {
            s.Id, s.Name, grade = (int)s.Grade, gradeName = GradeNames.Arabic(s.Grade),
            s.TeacherId, teacherName = s.Teacher?.Name
        }));
    }

    [HttpPost("subjects")]
    public async Task<IActionResult> AddSubject(SubjectInputDto dto)
    {
        var s = new Subject { Name = dto.Name.Trim(), Grade = dto.Grade, TeacherId = dto.TeacherId };
        _db.Subjects.Add(s);
        await _db.SaveChangesAsync();
        return Ok(new { s.Id });
    }

    [HttpDelete("subjects/{id:int}")]
    public async Task<IActionResult> DeleteSubject(int id)
    {
        var s = await _db.Subjects.FindAsync(id);
        if (s is null) return NotFound();
        _db.Subjects.Remove(s);
        await _db.SaveChangesAsync();
        return Ok();
    }

    // ============== الملازم ==============
    [HttpPost("booklets")]
    public async Task<ActionResult<BookletDto>> AddBooklet(BookletInputDto dto)
    {
        var b = new Booklet
        {
            Title = dto.Title.Trim(), SubjectName = dto.SubjectName.Trim(), Grade = dto.Grade,
            ImageUrl = dto.ImageUrl, FileUrl = dto.FileUrl, RequiresSubscription = dto.RequiresSubscription
        };
        _db.Booklets.Add(b);
        await _db.SaveChangesAsync();
        return Ok(b.ToDto());
    }

    [HttpDelete("booklets/{id:int}")]
    public async Task<IActionResult> DeleteBooklet(int id)
    {
        var b = await _db.Booklets.FindAsync(id);
        if (b is null) return NotFound();
        _db.Booklets.Remove(b);
        await _db.SaveChangesAsync();
        return Ok();
    }

    // ============== المحاضرات ==============
    [HttpGet("lectures")]
    public async Task<IEnumerable<LectureDto>> AllLectures()
    {
        var list = await _db.Lectures.Include(l => l.Subject)
            .OrderBy(l => l.Grade).ThenBy(l => l.SubjectId).ThenBy(l => l.OrderIndex).ToListAsync();
        return list.Select(l => l.ToDto());
    }

    [HttpPost("lectures")]
    public async Task<ActionResult<LectureDto>> AddLecture(LectureInputDto dto)
    {
        var l = new Lecture
        {
            Title = dto.Title.Trim(), Description = dto.Description, SubjectId = dto.SubjectId,
            Grade = dto.Grade, VideoUrl = dto.VideoUrl, FileUrl = dto.FileUrl, OrderIndex = dto.OrderIndex
        };
        _db.Lectures.Add(l);
        await _db.SaveChangesAsync();
        await _db.Entry(l).Reference(x => x.Subject).LoadAsync();

        // إشعار طلاب المرحلة بمحتوى جديد
        var grade = dto.Grade;
        var now = DateTime.UtcNow;
        var studentIds = await _db.StudentSubscriptions
            .Where(s => s.IsActive && s.EndAt > now && s.Package!.Grade == grade)
            .Select(s => s.StudentId).Distinct().ToListAsync();
        foreach (var sid in studentIds)
            await _rt.NotifyStudentAsync(sid, "محاضرة جديدة", $"تمت إضافة محاضرة: {l.Title}", NotificationType.NewContent);

        return Ok(l.ToDto());
    }

    [HttpDelete("lectures/{id:int}")]
    public async Task<IActionResult> DeleteLecture(int id)
    {
        var l = await _db.Lectures.FindAsync(id);
        if (l is null) return NotFound();
        _db.Lectures.Remove(l);
        await _db.SaveChangesAsync();
        return Ok();
    }

    // ============== الباقات ==============
    [HttpPost("packages")]
    public async Task<ActionResult<PackageDto>> AddPackage(PackageInputDto dto)
    {
        var p = new SubscriptionPackage
        {
            Name = dto.Name.Trim(), Grade = dto.Grade, SubjectsCount = dto.SubjectsCount,
            DurationDays = dto.DurationDays, Price = dto.Price, Description = dto.Description,
            Items = (dto.Items ?? new()).Select(i => new SubscriptionItem { SubjectName = i.SubjectName, TeacherName = i.TeacherName }).ToList()
        };
        _db.Packages.Add(p);
        await _db.SaveChangesAsync();
        return Ok(p.ToDto());
    }

    [HttpPut("packages/{id:int}")]
    public async Task<ActionResult<PackageDto>> UpdatePackage(int id, PackageInputDto dto)
    {
        var p = await _db.Packages.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();
        p.Name = dto.Name.Trim(); p.Grade = dto.Grade; p.SubjectsCount = dto.SubjectsCount;
        p.DurationDays = dto.DurationDays; p.Price = dto.Price; p.Description = dto.Description;
        _db.SubscriptionItems.RemoveRange(p.Items);
        p.Items = (dto.Items ?? new()).Select(i => new SubscriptionItem { SubjectName = i.SubjectName, TeacherName = i.TeacherName }).ToList();
        await _db.SaveChangesAsync();
        return Ok(p.ToDto());
    }

    [HttpDelete("packages/{id:int}")]
    public async Task<IActionResult> DeletePackage(int id)
    {
        var p = await _db.Packages.FindAsync(id);
        if (p is null) return NotFound();
        p.IsActive = false; // إخفاء بدل الحذف للحفاظ على الاشتراكات
        await _db.SaveChangesAsync();
        return Ok();
    }

    // ============== المدفوعات ==============
    [HttpGet("payments")]
    public async Task<IEnumerable<PaymentDto>> Payments([FromQuery] PaymentStatus? status)
    {
        var q = _db.Payments.Include(p => p.Student).Include(p => p.Package).AsQueryable();
        if (status is not null) q = q.Where(p => p.Status == status);
        var list = await q.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return list.Select(p => p.ToDto());
    }

    /// <summary>الموافقة على الدفع: تُنشئ كود تفعيل وتُرسله للطالب لحظياً</summary>
    [HttpPost("payments/{id:int}/approve")]
    public async Task<IActionResult> ApprovePayment(int id)
    {
        var p = await _db.Payments.Include(x => x.Package).Include(x => x.Student)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (p is null || p.Package is null) return NotFound();

        p.Status = PaymentStatus.Approved;
        p.ReviewedAt = DateTime.UtcNow;

        var code = new ActivationCode
        {
            Code = GenerateCode(),
            PackageId = p.PackageId,
            Grade = p.Package.Grade,
            DurationDays = p.Package.DurationDays,
            StudentId = p.StudentId,
            ExpiresAt = DateTime.UtcNow.AddDays(60)
        };
        _db.ActivationCodes.Add(code);
        await _db.SaveChangesAsync();

        await _rt.NotifyStudentAsync(p.StudentId, "تم تأكيد الدفع",
            $"تمت الموافقة على دفعتك. كود التفعيل الخاص بك: {code.Code}", NotificationType.Activation);

        return Ok(new { paymentId = p.Id, activationCode = code.Code, studentPhone = p.Student?.Phone });
    }

    [HttpPost("payments/{id:int}/reject")]
    public async Task<IActionResult> RejectPayment(int id, [FromBody] RejectDto body)
    {
        var p = await _db.Payments.Include(x => x.Student).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();
        p.Status = PaymentStatus.Rejected;
        p.AdminNote = body.Note;
        p.ReviewedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _rt.NotifyStudentAsync(p.StudentId, "تم رفض الدفع",
            body.Note ?? "يرجى التواصل مع الإدارة بخصوص وصل الدفع", NotificationType.Payment);
        return Ok();
    }

    // ============== أكواد التفعيل ==============
    [HttpGet("codes")]
    public async Task<IEnumerable<ActivationCodeDto>> Codes()
    {
        var list = await _db.ActivationCodes.Include(c => c.Package)
            .OrderByDescending(c => c.Id).Take(500).ToListAsync();
        return list.Select(c => c.ToDto());
    }

    [HttpPost("codes/generate")]
    public async Task<ActionResult<IEnumerable<ActivationCodeDto>>> GenerateCodes(GenerateCodesDto dto)
    {
        var pkg = await _db.Packages.FindAsync(dto.PackageId);
        if (pkg is null) return BadRequest(new { message = "الباقة غير موجودة" });

        var created = new List<ActivationCode>();
        for (var i = 0; i < dto.Count; i++)
        {
            created.Add(new ActivationCode
            {
                Code = GenerateCode(),
                PackageId = pkg.Id,
                Grade = pkg.Grade,
                DurationDays = dto.DurationDays ?? pkg.DurationDays,
                StudentId = dto.StudentId,
                ExpiresAt = DateTime.UtcNow.AddDays(90)
            });
        }
        _db.ActivationCodes.AddRange(created);
        await _db.SaveChangesAsync();

        foreach (var c in created) c.Package = pkg;
        return Ok(created.Select(c => c.ToDto()));
    }

    private static string GenerateCode()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var rnd = Random.Shared;
        var part = (int len) => new string(Enumerable.Range(0, len).Select(_ => chars[rnd.Next(chars.Length)]).ToArray());
        return $"NOOR-{part(4)}-{part(4)}";
    }
}

public record RejectDto(string? Note);
