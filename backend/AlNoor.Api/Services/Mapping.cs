using AlNoor.Api.Dtos;
using AlNoor.Api.Models;

namespace AlNoor.Api.Services;

/// <summary>تحويل الكيانات إلى DTOs مع أسماء عربية</summary>
public static class Mapping
{
    public static StudentDto ToDto(this Student s) => new(
        s.Id, s.FullName, s.Phone, s.Age, s.Grade, GradeNames.Arabic(s.Grade),
        s.SchoolName, s.IsBlocked, s.CreatedAt);

    public static TeacherDto ToDto(this Teacher t) =>
        new(t.Id, t.Name, t.Specialization, t.ImageUrl, t.Bio);

    public static BookletDto ToDto(this Booklet b) => new(
        b.Id, b.Title, b.SubjectName, b.Grade, GradeNames.Arabic(b.Grade),
        b.ImageUrl, b.FileUrl, b.RequiresSubscription);

    public static PackageDto ToDto(this SubscriptionPackage p) => new(
        p.Id, p.Name, p.Grade, GradeNames.Arabic(p.Grade), p.SubjectsCount,
        p.DurationDays, p.Price, p.Description,
        p.Items.Select(i => new SubscriptionItemDto(i.SubjectName, i.TeacherName)));

    public static LectureDto ToDto(this Lecture l) => new(
        l.Id, l.Title, l.Description, l.SubjectId, l.Subject?.Name ?? "",
        l.Grade, GradeNames.Arabic(l.Grade), l.VideoUrl, l.FileUrl, l.OrderIndex, l.CreatedAt);

    public static PaymentDto ToDto(this Payment p) => new(
        p.Id, p.StudentId, p.Student?.FullName ?? "", p.Student?.Phone ?? "",
        p.PackageId, p.Package?.Name ?? "", p.Method, MethodName(p.Method),
        p.ReceiptImageUrl, p.Status, StatusName(p.Status), p.AdminNote, p.CreatedAt, p.ReviewedAt);

    public static ActivationCodeDto ToDto(this ActivationCode c) => new(
        c.Id, c.Code, c.PackageId, c.Package?.Name ?? "", c.Grade, c.DurationDays,
        c.StudentId, c.IsUsed, c.CreatedAt, c.ExpiresAt);

    public static ChatMessageDto ToDto(this ChatMessage m) =>
        new(m.Id, m.StudentId, m.SenderRole, m.Content, m.IsRead, m.CreatedAt);

    public static NotificationDto ToDto(this Notification n) =>
        new(n.Id, n.Title, n.Body, n.Type, n.IsRead, n.CreatedAt);

    public static string MethodName(PaymentMethod m) => m switch
    {
        PaymentMethod.ElectronicPayment => "دفع إلكتروني",
        PaymentMethod.BankTransfer => "تحويل",
        _ => m.ToString()
    };

    public static string StatusName(PaymentStatus s) => s switch
    {
        PaymentStatus.Pending => "قيد المراجعة",
        PaymentStatus.Approved => "مقبول",
        PaymentStatus.Rejected => "مرفوض",
        _ => s.ToString()
    };
}
