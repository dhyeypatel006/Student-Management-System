using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Student_Management_System.Models;
using Student_Management_System.Models.Validation;

namespace Student_Management_System.ViewModels
{
    public class StudentIndexViewModel
    {
        public PaginatedList<StudentListItemViewModel> Students { get; set; } = new(Array.Empty<StudentListItemViewModel>(), 0, 1, 10);
        public string? SearchTerm { get; set; }
        public int? CourseId { get; set; }
        public StudentStatus? Status { get; set; }
        public string SortOrder { get; set; } = "newest";
        public int PageSize { get; set; } = 10;

        public IReadOnlyList<SelectListItem> CourseOptions { get; set; } = Array.Empty<SelectListItem>();
        public int TotalStudentsCount { get; set; }
        public int ActiveStudentsCount { get; set; }
        public int InactiveStudentsCount { get; set; }
    }

    public class StudentListItemViewModel
    {
        public int Id { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public DateOnly AdmissionDate { get; set; }
        public StudentStatus Status { get; set; }
    }

    public class StudentFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Student ID")]
        public string? StudentCode { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        [Remote(action: "VerifyEmail", controller: "Students", AdditionalFields = nameof(Id), ErrorMessage = "This email address is already registered to another student.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^\+?[0-9\s\-\(\)]{7,20}$", ErrorMessage = "Please enter a valid phone number (7–20 digits).")]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a gender.")]
        public Gender? Gender { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [ValidBirthDate(14, 100)]
        [Display(Name = "Date of Birth")]
        public DateOnly? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(300, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 300 characters.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a course.")]
        [Display(Name = "Course")]
        public int? CourseId { get; set; }

        [Required(ErrorMessage = "Admission date is required.")]
        [DataType(DataType.Date)]
        [NotFutureDate(ErrorMessage = "Admission date cannot be in the future.")]
        [Display(Name = "Admission Date")]
        public DateOnly? AdmissionDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Required(ErrorMessage = "Please select a status.")]
        [Display(Name = "Student Status")]
        public StudentStatus Status { get; set; } = StudentStatus.Active;

        public IReadOnlyList<SelectListItem> CourseOptions { get; set; } = Array.Empty<SelectListItem>();
    }

    public class StudentDetailsViewModel
    {
        public int Id { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Address { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string CourseDepartment { get; set; } = string.Empty;
        public int CourseDurationMonths { get; set; }
        public int CourseCredits { get; set; }
        public DateOnly AdmissionDate { get; set; }
        public StudentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
