using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Student_Management_System.Models;

namespace Student_Management_System.ViewModels
{
    public class CourseIndexViewModel
    {
        public IReadOnlyList<CourseListItemViewModel> Courses { get; set; } = Array.Empty<CourseListItemViewModel>();
        public string? SearchTerm { get; set; }
        public string? StatusFilter { get; set; }
        public int TotalCourses { get; set; }
        public int ActiveCourses { get; set; }
        public int TotalEnrolledStudents { get; set; }
    }

    public class CourseListItemViewModel
    {
        public int Id { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationMonths { get; set; }
        public int Credits { get; set; }
        public int? MaxCapacity { get; set; }
        public bool IsActive { get; set; }
        public int StudentCount { get; set; }
        public int ActiveStudentCount { get; set; }

        public double UtilizationPercent => MaxCapacity is > 0
            ? Math.Min(100, Math.Round((StudentCount * 100.0) / MaxCapacity.Value, 1))
            : 0;
    }

    public class CourseFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course code is required.")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Course code must be between 2 and 20 characters.")]
        [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Course code may only contain letters, numbers, and hyphens.")]
        [Remote(action: "VerifyCourseCode", controller: "Courses", AdditionalFields = nameof(Id), ErrorMessage = "This course code is already in use.")]
        [Display(Name = "Course Code")]
        public string CourseCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course name is required.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Course name must be between 2 and 120 characters.")]
        [Display(Name = "Course Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        [StringLength(80, ErrorMessage = "Department cannot exceed 80 characters.")]
        public string Department { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, 72, ErrorMessage = "Duration must be between 1 and 72 months.")]
        [Display(Name = "Duration (Months)")]
        public int DurationMonths { get; set; } = 12;

        [Required(ErrorMessage = "Credits are required.")]
        [Range(1, 20, ErrorMessage = "Credits must be between 1 and 20.")]
        public int Credits { get; set; } = 6;

        [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000 students.")]
        [Display(Name = "Max Capacity")]
        public int? MaxCapacity { get; set; } = 50;

        [Display(Name = "Course is active and open for enrollment")]
        public bool IsActive { get; set; } = true;
    }

    public class CourseDetailsViewModel
    {
        public int Id { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationMonths { get; set; }
        public int Credits { get; set; }
        public int? MaxCapacity { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public IReadOnlyList<StudentListItemViewModel> EnrolledStudents { get; set; } = Array.Empty<StudentListItemViewModel>();
        public IReadOnlyList<SelectListItem> AssignableStudents { get; set; } = Array.Empty<SelectListItem>();
        public IReadOnlyList<SelectListItem> OtherCourseOptions { get; set; } = Array.Empty<SelectListItem>();

        public int ActiveEnrolledCount => EnrolledStudents.Count(s => s.Status == StudentStatus.Active);
        public double UtilizationPercent => MaxCapacity is > 0
            ? Math.Min(100, Math.Round((EnrolledStudents.Count * 100.0) / MaxCapacity.Value, 1))
            : 0;
    }
}
