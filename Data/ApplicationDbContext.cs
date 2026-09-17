using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.Data;

/// <summary>
/// Entity Framework Core context for the attendance tracker.
/// </summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();

    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();

    public DbSet<Admin> Admins => Set<Admin>();

    public DbSet<StudentAccount> StudentAccounts => Set<StudentAccount>();

    public DbSet<ApplicationSetting> ApplicationSettings => Set<ApplicationSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(student => student.Id);

            entity.Property(student => student.StudentCode)
                .IsRequired()
                .HasMaxLength(32);
            entity.HasIndex(student => student.StudentCode).IsUnique();

            entity.Property(student => student.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(student => student.LastName).IsRequired().HasMaxLength(100);

            entity.Property(student => student.Email).HasMaxLength(256);
            entity.Property(student => student.PhoneNumber).HasMaxLength(20);

            entity.Property(student => student.ClassName).IsRequired().HasMaxLength(50);
            entity.Property(student => student.Section).IsRequired().HasMaxLength(50);

            entity.Property(student => student.EnrollmentDate).IsRequired();
            entity.Property(student => student.IsActive).HasDefaultValue(true);
            entity.Property(student => student.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            // SQLite does not enforce TEXT(n) lengths, so enforce them explicitly.
            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Students_StudentCode_Length", "length(\"StudentCode\") > 0 AND length(\"StudentCode\") <= 32");
                table.HasCheckConstraint("CK_Students_FirstName_Length", "length(\"FirstName\") > 0 AND length(\"FirstName\") <= 100");
                table.HasCheckConstraint("CK_Students_LastName_Length", "length(\"LastName\") > 0 AND length(\"LastName\") <= 100");
                table.HasCheckConstraint("CK_Students_Email_Length", "length(\"Email\") <= 256");
                table.HasCheckConstraint("CK_Students_PhoneNumber_Length", "length(\"PhoneNumber\") <= 20");
                table.HasCheckConstraint("CK_Students_ClassName_Length", "length(\"ClassName\") > 0 AND length(\"ClassName\") <= 50");
                table.HasCheckConstraint("CK_Students_Section_Length", "length(\"Section\") > 0 AND length(\"Section\") <= 50");
            });
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.HasKey(record => record.Id);

            entity.HasOne(record => record.Student)
                .WithMany(student => student.AttendanceRecords)
                .HasForeignKey(record => record.StudentId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            // A student can only have one attendance entry per day.
            entity.HasIndex(record => new { record.StudentId, record.Date }).IsUnique();

            // Supports the dashboard's "records for today" query.
            entity.HasIndex(record => record.Date);

            entity.Property(record => record.Remarks).HasMaxLength(500);
            entity.Property(record => record.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.ToTable(table =>
                table.HasCheckConstraint("CK_AttendanceRecords_Remarks_Length", "length(\"Remarks\") <= 500"));
        });

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(admin => admin.Id);
            entity.Property(admin => admin.Id).ValueGeneratedNever();

            entity.Property(admin => admin.Username)
                .IsRequired()
                .HasMaxLength(Admin.MaxUsernameLength);
            entity.Property(admin => admin.UsernameNormalized)
                .IsRequired()
                .HasMaxLength(Admin.MaxUsernameLength);
            entity.HasIndex(admin => admin.UsernameNormalized).IsUnique();

            entity.Property(admin => admin.PasswordHash).IsRequired().HasMaxLength(500);
            entity.Property(admin => admin.CreatedAt).IsRequired();
            entity.Property(admin => admin.FailedLoginAttempts).HasDefaultValue(0);
            entity.Property(admin => admin.MustChangePassword).HasDefaultValue(false);

            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Admins_Singleton", "\"Id\" = 1");
                table.HasCheckConstraint("CK_Admins_Username_Length", "length(\"Username\") > 0 AND length(\"Username\") <= 50");
                table.HasCheckConstraint("CK_Admins_UsernameNormalized_Length", "length(\"UsernameNormalized\") > 0 AND length(\"UsernameNormalized\") <= 50");
                table.HasCheckConstraint("CK_Admins_PasswordHash_Length", "length(\"PasswordHash\") > 0");
            });
        });

        modelBuilder.Entity<StudentAccount>(entity =>
        {
            entity.HasKey(account => account.Id);

            entity.HasOne(account => account.Student)
                .WithOne()
                .HasForeignKey<StudentAccount>(account => account.StudentId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.HasIndex(account => account.StudentId).IsUnique();

            entity.Property(account => account.Username)
                .IsRequired()
                .HasMaxLength(StudentAccount.MaxUsernameLength);
            entity.Property(account => account.UsernameNormalized)
                .IsRequired()
                .HasMaxLength(StudentAccount.MaxUsernameLength);
            entity.HasIndex(account => account.UsernameNormalized).IsUnique();

            entity.Property(account => account.PasswordHash).IsRequired().HasMaxLength(500);
            entity.Property(account => account.IsActive).HasDefaultValue(true);
            entity.Property(account => account.MustChangePassword).HasDefaultValue(false);
            entity.Property(account => account.FailedLoginAttempts).HasDefaultValue(0);
            entity.Property(account => account.CreatedAt).IsRequired();

            // SQLite does not enforce TEXT(n) lengths, so enforce them explicitly.
            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_StudentAccounts_StudentId_Positive", "\"StudentId\" > 0");
                table.HasCheckConstraint("CK_StudentAccounts_Username_Length", "length(\"Username\") > 0 AND length(\"Username\") <= 50");
                table.HasCheckConstraint("CK_StudentAccounts_UsernameNormalized_Length", "length(\"UsernameNormalized\") > 0 AND length(\"UsernameNormalized\") <= 50");
                table.HasCheckConstraint("CK_StudentAccounts_PasswordHash_Length", "length(\"PasswordHash\") > 0");
            });
        });

        modelBuilder.Entity<ApplicationSetting>(entity =>
        {
            entity.HasKey(setting => setting.Id);
            entity.Property(setting => setting.Id).ValueGeneratedNever();

            entity.Property(setting => setting.InstitutionName).IsRequired().HasMaxLength(100);
            entity.Property(setting => setting.InstitutionAddress).HasMaxLength(250);
            entity.Property(setting => setting.ContactInformation).HasMaxLength(200);
            entity.Property(setting => setting.AttendanceThreshold).IsRequired();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_ApplicationSettings_Singleton", "\"Id\" = 1");
                table.HasCheckConstraint("CK_ApplicationSettings_InstitutionName_Length", "length(\"InstitutionName\") > 0 AND length(\"InstitutionName\") <= 100");
                table.HasCheckConstraint("CK_ApplicationSettings_Address_Length", "length(\"InstitutionAddress\") <= 250");
                table.HasCheckConstraint("CK_ApplicationSettings_Contact_Length", "length(\"ContactInformation\") <= 200");
                table.HasCheckConstraint("CK_ApplicationSettings_Threshold_Range", "\"AttendanceThreshold\" >= 1 AND \"AttendanceThreshold\" <= 100");
            });

            var seededAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
            entity.HasData(new ApplicationSetting
            {
                Id = ApplicationSetting.SingletonId,
                InstitutionName = ApplicationSetting.DefaultInstitutionName,
                InstitutionAddress = null,
                ContactInformation = null,
                AttendanceThreshold = ApplicationSetting.DefaultAttendanceThreshold,
                CompactTables = false,
                UpdatedAt = seededAt
            });
        });
    }
}
