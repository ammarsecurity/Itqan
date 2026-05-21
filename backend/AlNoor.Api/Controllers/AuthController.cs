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
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    /// <summary>تسجيل / إنشاء حساب طالب جديد</summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(StudentRegisterDto dto)
    {
        var phone = dto.Phone.Trim();
        if (await _db.Students.AnyAsync(s => s.Phone == phone))
            return Conflict(new { message = "رقم الهاتف مسجّل مسبقاً، يمكنك تسجيل الدخول مباشرة" });

        var student = new Student
        {
            FullName = dto.FullName.Trim(),
            Phone = phone,
            Age = dto.Age,
            Grade = dto.Grade,
            SchoolName = dto.SchoolName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };
        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        var token = _tokens.CreateStudentToken(student);
        return Ok(new AuthResponseDto(token, "Student", student.ToDto()));
    }

    /// <summary>تسجيل دخول الطالب برقم الهاتف وكلمة المرور</summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(StudentLoginDto dto)
    {
        var phone = dto.Phone.Trim();
        var student = await _db.Students.FirstOrDefaultAsync(s => s.Phone == phone);
        if (student is null || !BCrypt.Net.BCrypt.Verify(dto.Password, student.PasswordHash))
            return Unauthorized(new { message = "رقم الهاتف أو كلمة المرور غير صحيحة" });
        if (student.IsBlocked)
            return StatusCode(403, new { message = "تم حظر هذا الحساب، يرجى التواصل مع الإدارة" });

        var token = _tokens.CreateStudentToken(student);
        return Ok(new AuthResponseDto(token, "Student", student.ToDto()));
    }

    /// <summary>تسجيل دخول الإدارة</summary>
    [HttpPost("admin/login")]
    public async Task<ActionResult<AuthResponseDto>> AdminLogin(AdminLoginDto dto)
    {
        var admin = await _db.Admins.FirstOrDefaultAsync(a => a.Username == dto.Username.Trim());
        if (admin is null || !BCrypt.Net.BCrypt.Verify(dto.Password, admin.PasswordHash))
            return Unauthorized(new { message = "اسم المستخدم أو كلمة المرور غير صحيحة" });

        var token = _tokens.CreateAdminToken(admin);
        return Ok(new AuthResponseDto(token, "Admin", new { admin.Id, admin.Name, admin.Username }));
    }

    /// <summary>بيانات الطالب الحالي</summary>
    [Authorize(Roles = "Student")]
    [HttpGet("me")]
    public async Task<ActionResult<StudentDto>> Me()
    {
        var student = await _db.Students.FindAsync(this.GetUserId());
        return student is null ? NotFound() : Ok(student.ToDto());
    }
}
