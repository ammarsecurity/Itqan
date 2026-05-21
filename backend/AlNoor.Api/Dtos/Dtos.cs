using System.ComponentModel.DataAnnotations;
using AlNoor.Api.Models;

namespace AlNoor.Api.Dtos;

// ====== المصادقة ======
public record StudentRegisterDto(
    [Required] string FullName,
    [Required] string Phone,
    [Range(5, 60)] int Age,
    [Required] Grade Grade,
    [Required] string SchoolName,
    [Required, MinLength(4)] string Password);

public record StudentLoginDto([Required] string Phone, [Required] string Password);
public record AdminLoginDto([Required] string Username, [Required] string Password);

public record AuthResponseDto(string Token, string Role, object User);

public record StudentDto(int Id, string FullName, string Phone, int Age,
    Grade Grade, string GradeName, string SchoolName, bool IsBlocked, DateTime CreatedAt);

// ====== المحتوى ======
public record TeacherDto(int Id, string Name, string Specialization, string? ImageUrl, string? Bio);

public record BookletDto(int Id, string Title, string SubjectName, Grade Grade,
    string GradeName, string? ImageUrl, string? FileUrl, bool RequiresSubscription);

public record SubscriptionItemDto(string SubjectName, string TeacherName);

public record PackageDto(int Id, string Name, Grade Grade, string GradeName,
    int SubjectsCount, int DurationDays, decimal Price, string? Description,
    IEnumerable<SubscriptionItemDto> Items);

public record LectureDto(int Id, string Title, string? Description, int SubjectId,
    string SubjectName, Grade Grade, string GradeName, string? VideoUrl,
    string? FileUrl, int OrderIndex, DateTime CreatedAt);

// ====== الدفع والتفعيل ======
public record CreatePaymentDto([Required] int PackageId, [Required] PaymentMethod Method);

public record PaymentDto(int Id, int StudentId, string StudentName, string StudentPhone,
    int PackageId, string PackageName, PaymentMethod Method, string MethodName,
    string? ReceiptImageUrl, PaymentStatus Status, string StatusName,
    string? AdminNote, DateTime CreatedAt, DateTime? ReviewedAt);

public record ActivateCodeDto([Required] string Code);

public record SubscriptionStatusDto(bool IsActive, int? PackageId, string? PackageName,
    DateTime? EndAt, int DaysRemaining);

public record ActivationCodeDto(int Id, string Code, int PackageId, string PackageName,
    Grade Grade, int DurationDays, int? StudentId, bool IsUsed, DateTime CreatedAt, DateTime? ExpiresAt);

public record GenerateCodesDto([Required] int PackageId, [Range(1, 500)] int Count, int? DurationDays, int? StudentId);

// ====== الدردشة والإشعارات ======
public record SendMessageDto([Required] string Content, int? StudentId);
public record ChatMessageDto(int Id, int StudentId, SenderRole SenderRole, string Content, bool IsRead, DateTime CreatedAt);
public record NotificationDto(int Id, string Title, string Body, NotificationType Type, bool IsRead, DateTime CreatedAt);

// ====== إدخالات الإدارة ======
public record TeacherInputDto([Required] string Name, [Required] string Specialization, string? ImageUrl, string? Bio);
public record SubjectInputDto([Required] string Name, [Required] Grade Grade, int? TeacherId);
public record BookletInputDto([Required] string Title, [Required] string SubjectName, [Required] Grade Grade, string? ImageUrl, string? FileUrl, bool RequiresSubscription = true);
public record LectureInputDto([Required] string Title, string? Description, [Required] int SubjectId, [Required] Grade Grade, string? VideoUrl, string? FileUrl, int OrderIndex = 0);
public record PackageInputDto([Required] string Name, [Required] Grade Grade, int SubjectsCount, int DurationDays, decimal Price, string? Description, List<SubscriptionItemDto>? Items);

// ====== المرجع ======
public record GradeRefDto(int Value, string Name);
