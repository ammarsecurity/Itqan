using AlNoor.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AlNoor.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IConfiguration config)
    {
        // إنشاء قاعدة البيانات والجداول تلقائياً عند أول تشغيل (بدون الحاجة لأوامر migration)
        await db.Database.EnsureCreatedAsync();

        // --- حساب الإدارة ---
        if (!await db.Admins.AnyAsync())
        {
            var u = config["AdminSeed:Username"] ?? "admin";
            var p = config["AdminSeed:Password"] ?? "admin123";
            var n = config["AdminSeed:Name"] ?? "مدير المنصة";
            db.Admins.Add(new Admin
            {
                Username = u,
                Name = n,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(p)
            });
            await db.SaveChangesAsync();
        }

        if (await db.Teachers.AnyAsync()) return; // البيانات الأولية مزروعة مسبقاً

        // --- الأساتذة ---
        var ahmed = new Teacher { Name = "الأستاذ أحمد", Specialization = "أستاذ الفيزياء", ImageUrl = "/uploads/sample/teacher1.png", Bio = "خبرة 12 عاماً في تدريس الفيزياء" };
        var ali = new Teacher { Name = "الأستاذ علي", Specialization = "أستاذ الرياضيات", ImageUrl = "/uploads/sample/teacher2.png", Bio = "متخصص في الرياضيات للمرحلة الإعدادية" };
        var mohammed = new Teacher { Name = "الأستاذ محمد", Specialization = "أستاذ الكيمياء", ImageUrl = "/uploads/sample/teacher3.png", Bio = "أسلوب مبسّط في شرح الكيمياء" };
        var sara = new Teacher { Name = "الأستاذة سارة", Specialization = "أستاذة اللغة الإنجليزية", ImageUrl = "/uploads/sample/teacher4.png", Bio = "تطوير مهارات اللغة الإنجليزية" };
        db.Teachers.AddRange(ahmed, ali, mohammed, sara);
        await db.SaveChangesAsync();

        // --- المواد ---
        var phys3 = new Subject { Name = "الفيزياء", Grade = Grade.ThirdIntermediate, TeacherId = ahmed.Id };
        var math3 = new Subject { Name = "الرياضيات", Grade = Grade.ThirdIntermediate, TeacherId = ali.Id };
        var chem3 = new Subject { Name = "الكيمياء", Grade = Grade.ThirdIntermediate, TeacherId = mohammed.Id };
        var eng3 = new Subject { Name = "اللغة الإنجليزية", Grade = Grade.ThirdIntermediate, TeacherId = sara.Id };
        var phys6 = new Subject { Name = "الفيزياء", Grade = Grade.SixthScientific, TeacherId = ahmed.Id };
        var math6 = new Subject { Name = "الرياضيات", Grade = Grade.SixthScientific, TeacherId = ali.Id };
        db.Subjects.AddRange(phys3, math3, chem3, eng3, phys6, math6);
        await db.SaveChangesAsync();

        // --- الملازم ---
        db.Booklets.AddRange(
            new Booklet { Title = "ملزمة الفيزياء", SubjectName = "الفيزياء", Grade = Grade.ThirdIntermediate, ImageUrl = "/uploads/sample/booklet1.png", FileUrl = "/uploads/sample/physics3.pdf" },
            new Booklet { Title = "ملزمة الرياضيات", SubjectName = "الرياضيات", Grade = Grade.SixthScientific, ImageUrl = "/uploads/sample/booklet2.png", FileUrl = "/uploads/sample/math6.pdf" },
            new Booklet { Title = "ملزمة الكيمياء", SubjectName = "الكيمياء", Grade = Grade.ThirdIntermediate, ImageUrl = "/uploads/sample/booklet3.png", FileUrl = "/uploads/sample/chem3.pdf" }
        );

        // --- باقات الاشتراك ---
        var pkg3 = new SubscriptionPackage
        {
            Name = "اشتراك الثالث المتوسط",
            Grade = Grade.ThirdIntermediate,
            SubjectsCount = 6,
            DurationDays = 120,
            Price = 25000m,
            Description = "اشتراك للمرحلة كاملة يشمل جميع المواد والمحاضرات والملازم",
            Items = new List<SubscriptionItem>
            {
                new() { SubjectName = "الفيزياء", TeacherName = "الأستاذ أحمد" },
                new() { SubjectName = "الرياضيات", TeacherName = "الأستاذ علي" },
                new() { SubjectName = "الكيمياء", TeacherName = "الأستاذ محمد" },
                new() { SubjectName = "اللغة الإنجليزية", TeacherName = "الأستاذة سارة" }
            }
        };
        var pkg6 = new SubscriptionPackage
        {
            Name = "اشتراك السادس العلمي",
            Grade = Grade.SixthScientific,
            SubjectsCount = 6,
            DurationDays = 180,
            Price = 40000m,
            Description = "اشتراك للمرحلة كاملة يشمل جميع المواد والمحاضرات والملازم",
            Items = new List<SubscriptionItem>
            {
                new() { SubjectName = "الفيزياء", TeacherName = "الأستاذ أحمد" },
                new() { SubjectName = "الرياضيات", TeacherName = "الأستاذ علي" }
            }
        };
        db.Packages.AddRange(pkg3, pkg6);
        await db.SaveChangesAsync();

        // --- محاضرات نموذجية ---
        db.Lectures.AddRange(
            new Lecture { Title = "مقدمة في الفيزياء - الحركة", SubjectId = phys3.Id, Grade = Grade.ThirdIntermediate, VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4", Description = "شرح مفاهيم الحركة والسرعة", OrderIndex = 1 },
            new Lecture { Title = "قوانين نيوتن", SubjectId = phys3.Id, Grade = Grade.ThirdIntermediate, VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4", Description = "القوانين الثلاثة للحركة", OrderIndex = 2 },
            new Lecture { Title = "الجبر - المعادلات", SubjectId = math3.Id, Grade = Grade.ThirdIntermediate, VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4", Description = "حل المعادلات من الدرجة الأولى", OrderIndex = 1 }
        );
        await db.SaveChangesAsync();
    }
}
