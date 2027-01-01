using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Student_Management_System.Models;

namespace Student_Management_System.Data
{
    public class ApplicationDbContext : IdentityDbContext<AdminUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Map ASP.NET Core Identity tables to clean, domain-specific names.
            builder.Entity<AdminUser>(entity =>
            {
                entity.ToTable("AdminUsers");
                entity.Property(u => u.FullName).HasMaxLength(100).IsRequired();
                entity.Property(u => u.Department).HasMaxLength(80);
            });
            builder.Entity<IdentityRole>().ToTable("AdminRoles");
            builder.Entity<IdentityUserRole<string>>().ToTable("AdminUserRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("AdminUserClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("AdminUserLogins");
            builder.Entity<IdentityUserToken<string>>().ToTable("AdminUserTokens");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("AdminRoleClaims");

            // SQL Server sequence used for collision-free, auto-generated Student IDs (e.g., STU-2026-0001).
            builder.HasSequence<int>("StudentCodeSeq")
                .StartsAt(1)
                .IncrementsBy(1);

            builder.Entity<Course>(entity =>
            {
                entity.ToTable("Courses");
                entity.HasKey(c => c.Id);

                entity.Property(c => c.CourseCode)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(c => c.Name)
                    .HasMaxLength(120)
                    .IsRequired();

                entity.Property(c => c.Department)
                    .HasMaxLength(80)
                    .IsRequired();

                entity.Property(c => c.Description)
                    .HasMaxLength(500);

                entity.HasIndex(c => c.CourseCode)
                    .IsUnique()
                    .HasDatabaseName("IX_Courses_CourseCode_Unique");

                entity.HasIndex(c => c.Name)
                    .HasDatabaseName("IX_Courses_Name");
            });

            builder.Entity<Student>(entity =>
            {
                entity.ToTable("Students");
                entity.HasKey(s => s.Id);

                entity.Property(s => s.StudentCode)
                    .HasMaxLength(25)
                    .IsRequired();

                entity.Property(s => s.FullName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(s => s.Email)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(s => s.PhoneNumber)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(s => s.Address)
                    .HasMaxLength(300)
                    .IsRequired();

                entity.Property(s => s.Gender)
                    .HasConversion<string>()
                    .HasMaxLength(16)
                    .IsRequired();

                entity.Property(s => s.Status)
                    .HasConversion<string>()
                    .HasMaxLength(16)
                    .IsRequired();

                // Unique constraints for data integrity.
                entity.HasIndex(s => s.StudentCode)
                    .IsUnique()
                    .HasDatabaseName("IX_Students_StudentCode_Unique");

                entity.HasIndex(s => s.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Students_Email_Unique");

                // Performance indexes for common filters, searches, and dashboard aggregations.
                entity.HasIndex(s => s.Status)
                    .HasDatabaseName("IX_Students_Status");

                entity.HasIndex(s => s.AdmissionDate)
                    .HasDatabaseName("IX_Students_AdmissionDate");

                entity.HasIndex(s => s.FullName)
                    .HasDatabaseName("IX_Students_FullName");

                // Restrict cascade delete so courses with enrolled students cannot be deleted accidentally.
                entity.HasOne(s => s.Course)
                    .WithMany(c => c.Students)
                    .HasForeignKey(s => s.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
