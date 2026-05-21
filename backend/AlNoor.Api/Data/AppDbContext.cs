using AlNoor.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AlNoor.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Booklet> Booklets => Set<Booklet>();
    public DbSet<SubscriptionPackage> Packages => Set<SubscriptionPackage>();
    public DbSet<SubscriptionItem> SubscriptionItems => Set<SubscriptionItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ActivationCode> ActivationCodes => Set<ActivationCode>();
    public DbSet<StudentSubscription> StudentSubscriptions => Set<StudentSubscription>();
    public DbSet<Lecture> Lectures => Set<Lecture>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Student>().HasIndex(s => s.Phone).IsUnique();
        b.Entity<Admin>().HasIndex(a => a.Username).IsUnique();
        b.Entity<ActivationCode>().HasIndex(c => c.Code).IsUnique();

        b.Entity<Payment>().Property(p => p.Method).HasConversion<int>();
        b.Entity<Payment>().Property(p => p.Status).HasConversion<int>();
        b.Entity<SubscriptionPackage>().Property(p => p.Price).HasPrecision(12, 2);

        // العلاقات + حذف متسلسل آمن
        b.Entity<Subject>()
            .HasOne(s => s.Teacher).WithMany(t => t.Subjects)
            .HasForeignKey(s => s.TeacherId).OnDelete(DeleteBehavior.SetNull);

        b.Entity<Lecture>()
            .HasOne(l => l.Subject).WithMany(s => s.Lectures)
            .HasForeignKey(l => l.SubjectId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<SubscriptionItem>()
            .HasOne(i => i.Package).WithMany(p => p.Items)
            .HasForeignKey(i => i.PackageId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<Payment>()
            .HasOne(p => p.Student).WithMany(s => s.Payments)
            .HasForeignKey(p => p.StudentId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<StudentSubscription>()
            .HasOne(ss => ss.Student).WithMany(s => s.Subscriptions)
            .HasForeignKey(ss => ss.StudentId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<ChatMessage>()
            .HasOne(c => c.Student).WithMany()
            .HasForeignKey(c => c.StudentId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<Notification>()
            .HasOne(n => n.Student).WithMany()
            .HasForeignKey(n => n.StudentId).OnDelete(DeleteBehavior.Cascade);
    }
}
