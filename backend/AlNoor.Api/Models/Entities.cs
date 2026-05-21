using System.ComponentModel.DataAnnotations;

namespace AlNoor.Api.Models;

/// <summary>الطالب</summary>
public class Student
{
    public int Id { get; set; }
    [MaxLength(150)] public string FullName { get; set; } = string.Empty;   // الاسم الثلاثي
    [MaxLength(20)] public string Phone { get; set; } = string.Empty;        // رقم الهاتف (معرّف الدخول)
    public int Age { get; set; }                                            // العمر
    public Grade Grade { get; set; }                                        // المرحلة الدراسية
    [MaxLength(150)] public string SchoolName { get; set; } = string.Empty; // اسم المدرسة
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<StudentSubscription> Subscriptions { get; set; } = new List<StudentSubscription>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

/// <summary>الأستاذ</summary>
public class Teacher
{
    public int Id { get; set; }
    [MaxLength(150)] public string Name { get; set; } = string.Empty;
    [MaxLength(120)] public string Specialization { get; set; } = string.Empty; // الاختصاص (أستاذ الفيزياء...)
    [MaxLength(500)] public string? ImageUrl { get; set; }
    [MaxLength(1000)] public string? Bio { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}

/// <summary>المادة الدراسية</summary>
public class Subject
{
    public int Id { get; set; }
    [MaxLength(120)] public string Name { get; set; } = string.Empty;
    public Grade Grade { get; set; }
    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }

    public ICollection<Lecture> Lectures { get; set; } = new List<Lecture>();
}

/// <summary>الملزمة</summary>
public class Booklet
{
    public int Id { get; set; }
    [MaxLength(200)] public string Title { get; set; } = string.Empty;      // اسم الملزمة
    [MaxLength(120)] public string SubjectName { get; set; } = string.Empty; // المادة
    public Grade Grade { get; set; }                                        // المرحلة
    [MaxLength(500)] public string? ImageUrl { get; set; }                  // صورة الملزمة
    [MaxLength(500)] public string? FileUrl { get; set; }                   // ملف العرض/التحميل
    public bool RequiresSubscription { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>باقة الاشتراك (للمرحلة كاملة)</summary>
public class SubscriptionPackage
{
    public int Id { get; set; }
    [MaxLength(150)] public string Name { get; set; } = string.Empty;  // اشتراك الثالث المتوسط
    public Grade Grade { get; set; }
    public int SubjectsCount { get; set; }                             // عدد المواد
    public int DurationDays { get; set; }                              // مدة الاشتراك بالأيام
    public decimal Price { get; set; }                                 // السعر
    [MaxLength(1000)] public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<SubscriptionItem> Items { get; set; } = new List<SubscriptionItem>();
}

/// <summary>عنصر داخل الباقة (مادة + أستاذ) للعرض</summary>
public class SubscriptionItem
{
    public int Id { get; set; }
    public int PackageId { get; set; }
    public SubscriptionPackage? Package { get; set; }
    [MaxLength(120)] public string SubjectName { get; set; } = string.Empty; // الفيزياء
    [MaxLength(150)] public string TeacherName { get; set; } = string.Empty; // الأستاذ أحمد
}

/// <summary>الدفع / الوصل</summary>
public class Payment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public int PackageId { get; set; }
    public SubscriptionPackage? Package { get; set; }
    public PaymentMethod Method { get; set; }
    [MaxLength(500)] public string? ReceiptImageUrl { get; set; } // صورة الوصل
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    [MaxLength(500)] public string? AdminNote { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
}

/// <summary>كود التفعيل</summary>
public class ActivationCode
{
    public int Id { get; set; }
    [MaxLength(40)] public string Code { get; set; } = string.Empty;
    public int PackageId { get; set; }
    public SubscriptionPackage? Package { get; set; }
    public Grade Grade { get; set; }
    public int DurationDays { get; set; }
    public int? StudentId { get; set; }     // الطالب المخصص له (اختياري)
    public Student? Student { get; set; }
    public bool IsUsed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ActivatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

/// <summary>اشتراك الطالب الفعّال</summary>
public class StudentSubscription
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public int PackageId { get; set; }
    public SubscriptionPackage? Package { get; set; }
    public int? ActivationCodeId { get; set; }
    public DateTime StartAt { get; set; } = DateTime.UtcNow;
    public DateTime EndAt { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>المحاضرة / المحتوى التعليمي</summary>
public class Lecture
{
    public int Id { get; set; }
    [MaxLength(200)] public string Title { get; set; } = string.Empty;
    [MaxLength(1000)] public string? Description { get; set; }
    public int SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public Grade Grade { get; set; }
    [MaxLength(500)] public string? VideoUrl { get; set; }   // فيديو المحاضرة
    [MaxLength(500)] public string? FileUrl { get; set; }    // ملف تعليمي / ملزمة
    public int OrderIndex { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>حساب الإدارة</summary>
public class Admin
{
    public int Id { get; set; }
    [MaxLength(80)] public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    [MaxLength(150)] public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>رسالة الدردشة المباشرة</summary>
public class ChatMessage
{
    public int Id { get; set; }
    public int StudentId { get; set; }      // محادثة الطالب مع الإدارة
    public Student? Student { get; set; }
    public SenderRole SenderRole { get; set; }
    [MaxLength(2000)] public string Content { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>إشعار</summary>
public class Notification
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    [MaxLength(200)] public string Title { get; set; } = string.Empty;
    [MaxLength(1000)] public string Body { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
