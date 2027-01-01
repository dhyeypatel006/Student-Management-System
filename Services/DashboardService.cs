using Microsoft.EntityFrameworkCore;
using Student_Management_System.Data;
using Student_Management_System.Models;
using Student_Management_System.ViewModels;

namespace Student_Management_System.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardDataAsync(CancellationToken cancellationToken = default);
    }

    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _db;

        public DashboardService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync(CancellationToken cancellationToken = default)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var startOfMonth = new DateOnly(today.Year, today.Month, 1);

            var statusCounts = await _db.Students
                .AsNoTracking()
                .GroupBy(s => s.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            var activeStudents = statusCounts.FirstOrDefault(x => x.Status == StudentStatus.Active)?.Count ?? 0;
            var inactiveStudents = statusCounts.FirstOrDefault(x => x.Status == StudentStatus.Inactive)?.Count ?? 0;
            var totalStudents = activeStudents + inactiveStudents;

            var genderCounts = await _db.Students
                .AsNoTracking()
                .GroupBy(s => s.Gender)
                .Select(g => new { Gender = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            var totalCourses = await _db.Courses.AsNoTracking().CountAsync(cancellationToken);
            var activeCourses = await _db.Courses.AsNoTracking().CountAsync(c => c.IsActive, cancellationToken);
            var newThisMonth = await _db.Students
                .AsNoTracking()
                .CountAsync(s => s.AdmissionDate >= startOfMonth, cancellationToken);

            var recentStudents = await _db.Students
                .AsNoTracking()
                .Include(s => s.Course)
                .OrderByDescending(s => s.AdmissionDate)
                .ThenByDescending(s => s.Id)
                .Take(6)
                .Select(s => new RecentStudentItem
                {
                    Id = s.Id,
                    StudentCode = s.StudentCode,
                    FullName = s.FullName,
                    Email = s.Email,
                    CourseName = s.Course != null ? s.Course.Name : "Unassigned",
                    CourseCode = s.Course != null ? s.Course.CourseCode : "—",
                    AdmissionDate = s.AdmissionDate,
                    Status = s.Status
                })
                .ToListAsync(cancellationToken);

            var courseStats = await _db.Courses
                .AsNoTracking()
                .OrderByDescending(c => c.Students.Count)
                .ThenBy(c => c.Name)
                .Select(c => new CourseStatItem
                {
                    CourseId = c.Id,
                    CourseCode = c.CourseCode,
                    CourseName = c.Name,
                    StudentCount = c.Students.Count,
                    ActiveCount = c.Students.Count(s => s.Status == StudentStatus.Active),
                    MaxCapacity = c.MaxCapacity
                })
                .ToListAsync(cancellationToken);

            // Build last 6 months enrollment trend (zero-filled for months without admissions).
            var firstTrendMonth = startOfMonth.AddMonths(-5);
            var monthlyRaw = await _db.Students
                .AsNoTracking()
                .Where(s => s.AdmissionDate >= firstTrendMonth)
                .GroupBy(s => new { s.AdmissionDate.Year, s.AdmissionDate.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                .ToListAsync(cancellationToken);

            var monthlyPoints = new List<MonthlyEnrollmentPoint>(6);
            for (var i = 0; i < 6; i++)
            {
                var monthDate = firstTrendMonth.AddMonths(i);
                var count = monthlyRaw
                    .FirstOrDefault(m => m.Year == monthDate.Year && m.Month == monthDate.Month)?.Count ?? 0;

                monthlyPoints.Add(new MonthlyEnrollmentPoint
                {
                    Label = monthDate.ToString("MMM yyyy"),
                    Count = count
                });
            }

            return new DashboardViewModel
            {
                TotalStudents = totalStudents,
                ActiveStudents = activeStudents,
                InactiveStudents = inactiveStudents,
                TotalCourses = totalCourses,
                ActiveCourses = activeCourses,
                NewThisMonth = newThisMonth,
                ActiveRatePercentage = totalStudents == 0 ? 0 : Math.Round((activeStudents * 100.0) / totalStudents, 1),
                AverageStudentsPerCourse = totalCourses == 0 ? 0 : Math.Round((double)totalStudents / totalCourses, 1),
                MaleCount = genderCounts.FirstOrDefault(x => x.Gender == Gender.Male)?.Count ?? 0,
                FemaleCount = genderCounts.FirstOrDefault(x => x.Gender == Gender.Female)?.Count ?? 0,
                OtherGenderCount = genderCounts.FirstOrDefault(x => x.Gender == Gender.Other)?.Count ?? 0,
                RecentStudents = recentStudents,
                CourseStats = courseStats,
                MonthlyEnrollments = monthlyPoints
            };
        }
    }
}
