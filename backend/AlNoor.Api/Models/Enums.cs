namespace AlNoor.Api.Models;

/// <summary>المراحل الدراسية</summary>
public enum Grade
{
    FirstIntermediate = 1,   // الأول المتوسط
    SecondIntermediate = 2,  // الثاني المتوسط
    ThirdIntermediate = 3,   // الثالث المتوسط
    FourthScientific = 4,     // الرابع العلمي
    FifthScientific = 5,      // الخامس العلمي
    SixthScientific = 6       // السادس العلمي
}

public enum PaymentMethod
{
    ElectronicPayment = 1, // دفع إلكتروني
    BankTransfer = 2       // تحويل
}

public enum PaymentStatus
{
    Pending = 0,   // قيد المراجعة
    Approved = 1,  // مقبول
    Rejected = 2   // مرفوض
}

public enum SenderRole
{
    Student = 0,
    Admin = 1
}

public enum NotificationType
{
    General = 0,
    Activation = 1,     // كود تفعيل
    NewContent = 2,     // محتوى جديد
    Subscription = 3,   // حالة الاشتراك
    Payment = 4         // حالة الدفع
}

/// <summary>أسماء المراحل بالعربية</summary>
public static class GradeNames
{
    public static string Arabic(Grade g) => g switch
    {
        Grade.FirstIntermediate => "الأول المتوسط",
        Grade.SecondIntermediate => "الثاني المتوسط",
        Grade.ThirdIntermediate => "الثالث المتوسط",
        Grade.FourthScientific => "الرابع العلمي",
        Grade.FifthScientific => "الخامس العلمي",
        Grade.SixthScientific => "السادس العلمي",
        _ => g.ToString()
    };
}
