using Student_Management_System.Models;

namespace Student_Management_System.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int ActiveStudents { get; set; }
        public int InactiveStudents { get; set; }
        public int TotalCourses { get; set; }
        public int ActiveCourses { get; set; }
        public int NewThisMonth { get; set; }
        public double ActiveRatePercentage { get; set; }
        public double AverageStudentsPerCourse { get; set; }

        public int MaleCount { get; set; }
        public int FemaleCount { get; set; }
        public int OtherGenderCount { get; set; }

        public IReadOnlyList<RecentStudentItem> RecentStudents { get; set; } = Array.Empty<RecentStudentItem>();
        public IReadOnlyList<CourseStatItem> CourseStats { get; set; } = Array.Empty<CourseStatItem>();
        public IReadOnlyList<MonthlyEnrollmentPoint> MonthlyEnrollments { get; set; } = Array.Empty<MonthlyEnrollmentPoint>();
    }

    public class RecentStudentItem
    {
        public int Id { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public DateOnly AdmissionDate { get; set; }
        public StudentStatus Status { get; set; }
    }

    public class CourseStatItem
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public int StudentCount { get; set; }
        public int ActiveCount { get; set; }
        public int? MaxCapacity { get; set; }
        public double UtilizationPercent => MaxCapacity is > 0
            ? Math.Min(100, Math.Round((StudentCount * 100.0) / MaxCapacity.Value, 1))
            : 0;
    }

    public class MonthlyEnrollmentPoint
    {
        public string Label { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
