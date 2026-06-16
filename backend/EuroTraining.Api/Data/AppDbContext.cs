using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EuroTraining.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseSeries> CourseSeries => Set<CourseSeries>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<EnrollmentDocument> EnrollmentDocuments => Set<EnrollmentDocument>();
    public DbSet<PaymentPlan> PaymentPlans => Set<PaymentPlan>();
    public DbSet<Installment> Installments => Set<Installment>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();
    public DbSet<Diploma> Diplomas => Set<Diploma>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Feature modules register their entities via IEntityTypeConfiguration<> classes
        // under Data/Configurations/ — auto-discovered here so AppDbContext stays untouched.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Branch
        modelBuilder.Entity<Branch>(e =>
        {
            e.ToTable("branches");
        });

        // Course
        modelBuilder.Entity<Course>(e =>
        {
            e.ToTable("courses");
            e.HasIndex(c => c.Slug).IsUnique();
            e.Property(c => c.Domain)
                .HasConversion(new EnumToStringConverter<CourseDomain>())
                .HasColumnType("text");
            e.Property(c => c.ProgramType)
                .HasConversion(new EnumToStringConverter<ProgramType>())
                .HasColumnType("text");
            e.Property(c => c.StudyRequirement)
                .HasConversion(new EnumToStringConverter<EducationLevel>())
                .HasColumnType("text");
            e.Property(c => c.Competencies)
                .HasColumnType("text[]");
        });

        // CourseSeries
        modelBuilder.Entity<CourseSeries>(e =>
        {
            e.ToTable("course_series");
            e.Property(cs => cs.Status)
                .HasConversion(new EnumToStringConverter<SeriesStatus>())
                .HasColumnType("text");
            e.HasOne(cs => cs.Course)
                .WithMany(c => c.Series)
                .HasForeignKey(cs => cs.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(cs => cs.Branch)
                .WithMany(b => b.Series)
                .HasForeignKey(cs => cs.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(cs => cs.Trainer)
                .WithMany()
                .HasForeignKey(cs => cs.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
            e.Ignore(cs => cs.SeatsAvailable);
        });

        // Trainer
        modelBuilder.Entity<Trainer>(e =>
        {
            e.ToTable("trainers");
            e.HasOne(t => t.Branch)
                .WithMany(b => b.Trainers)
                .HasForeignKey(t => t.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Room
        modelBuilder.Entity<Room>(e =>
        {
            e.ToTable("rooms");
            e.Property(r => r.Type)
                .HasConversion(new EnumToStringConverter<RoomType>())
                .HasColumnType("text");
            e.HasOne(r => r.Branch)
                .WithMany(b => b.Rooms)
                .HasForeignKey(r => r.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Student
        modelBuilder.Entity<Student>(e =>
        {
            e.ToTable("students");
            e.Property(s => s.EducationLevel)
                .HasConversion(new EnumToStringConverter<EducationLevel>())
                .HasColumnType("text");
        });

        // Enrollment
        modelBuilder.Entity<Enrollment>(e =>
        {
            e.ToTable("enrollments");
            e.HasIndex(en => en.PublicRef).IsUnique();
            e.Property(en => en.Status)
                .HasConversion(new EnumToStringConverter<EnrollmentStatus>())
                .HasColumnType("text");
            e.HasOne(en => en.Student)
                .WithMany()
                .HasForeignKey(en => en.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(en => en.CourseSeries)
                .WithMany()
                .HasForeignKey(en => en.CourseSeriesId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasMany(en => en.Documents)
                .WithOne(d => d.Enrollment)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(en => en.PaymentPlan)
                .WithOne(pp => pp.Enrollment)
                .HasForeignKey<PaymentPlan>(pp => pp.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(en => en.Voucher)
                .WithMany()
                .HasForeignKey(en => en.VoucherId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // EnrollmentDocument
        modelBuilder.Entity<EnrollmentDocument>(e =>
        {
            e.ToTable("enrollment_documents");
            e.Property(d => d.Type)
                .HasConversion(new EnumToStringConverter<DocumentType>())
                .HasColumnType("text");
            e.Property(d => d.Status)
                .HasConversion(new EnumToStringConverter<DocumentStatus>())
                .HasColumnType("text");
        });

        // PaymentPlan
        modelBuilder.Entity<PaymentPlan>(e =>
        {
            e.ToTable("payment_plans");
            e.HasIndex(pp => pp.EnrollmentId).IsUnique();
            e.HasMany(pp => pp.Installments)
                .WithOne(i => i.PaymentPlan)
                .HasForeignKey(i => i.PaymentPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Installment
        modelBuilder.Entity<Installment>(e =>
        {
            e.ToTable("installments");
            e.Property(i => i.Status)
                .HasConversion(new EnumToStringConverter<InstallmentStatus>())
                .HasColumnType("text");
            e.Property(i => i.PaymentMethod)
                .HasConversion(new EnumToStringConverter<PaymentMethod>())
                .HasColumnType("text");
            e.HasOne(i => i.Invoice)
                .WithOne(inv => inv.Installment)
                .HasForeignKey<Invoice>(inv => inv.InstallmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Invoice
        modelBuilder.Entity<Invoice>(e =>
        {
            e.ToTable("invoices");
            e.HasIndex(inv => inv.InstallmentId).IsUnique();
            e.Property(inv => inv.Status)
                .HasConversion(new EnumToStringConverter<InvoiceStatus>())
                .HasColumnType("text");
        });

        // Exam
        modelBuilder.Entity<Exam>(e =>
        {
            e.ToTable("exams");
            e.HasOne(ex => ex.CourseSeries)
                .WithMany()
                .HasForeignKey(ex => ex.CourseSeriesId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ExamResult
        modelBuilder.Entity<ExamResult>(e =>
        {
            e.ToTable("exam_results");
            e.HasOne(er => er.Exam)
                .WithMany()
                .HasForeignKey(er => er.ExamId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(er => er.Student)
                .WithMany()
                .HasForeignKey(er => er.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Diploma
        modelBuilder.Entity<Diploma>(e =>
        {
            e.ToTable("diplomas");
            e.HasIndex(d => d.Number).IsUnique();
            e.HasIndex(d => d.VerificationCode).IsUnique();
            e.HasOne(d => d.Student)
                .WithMany()
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(d => d.Course)
                .WithMany()
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(d => d.Branch)
                .WithMany()
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Lead
        modelBuilder.Entity<Lead>(e =>
        {
            e.ToTable("leads");
            e.Property(l => l.Status)
                .HasConversion(new EnumToStringConverter<LeadStatus>())
                .HasColumnType("text");
            e.HasOne(l => l.Course)
                .WithMany()
                .HasForeignKey(l => l.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(l => l.Branch)
                .WithMany()
                .HasForeignKey(l => l.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(l => l.Operator)
                .WithMany()
                .HasForeignKey(l => l.OperatorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Voucher
        modelBuilder.Entity<Voucher>(e =>
        {
            e.ToTable("vouchers");
            e.HasIndex(v => v.Code).IsUnique();
            e.Property(v => v.Status)
                .HasConversion(new EnumToStringConverter<VoucherStatus>())
                .HasColumnType("text");
        });

        // User
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Role)
                .HasConversion(new EnumToStringConverter<UserRole>())
                .HasColumnType("text");
            e.HasOne(u => u.Branch)
                .WithMany()
                .HasForeignKey(u => u.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
