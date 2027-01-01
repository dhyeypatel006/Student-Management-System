using System.ComponentModel.DataAnnotations;
using Student_Management_System.Models.Validation;

namespace Student_Management_System.Models
{
    public class Student
    {
        public int Id { get; set; }

        /// <summary>
        /// Auto-generated human-readable identifier (e.g., STU-2026-0001).
        /// </summary>
        [Required]
        [StringLength(25)]
        [Display(Name = "Student ID")]
        public string StudentCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^\+?[0-9\s\-\(\)]{7,20}$", ErrorMessage = "Please enter a valid phone number (7–20 digits).")]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a gender.")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [ValidBirthDate(14, 100)]
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(300, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 300 characters.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a course.")]
        [Display(Name = "Course")]
        public int CourseId { get; set; }

        // Navigation property: Each student belongs to one course.
        public Course? Course { get; set; }

        [Required(ErrorMessage = "Admission date is required.")]
        [DataType(DataType.Date)]
        [NotFutureDate(ErrorMessage = "Admission date cannot be in the future.")]
        [Display(Name = "Admission Date")]
        public DateOnly AdmissionDate { get; set; }

        [Required(ErrorMessage = "Please select a student status.")]
        [Display(Name = "Status")]
        public StudentStatus Status { get; set; } = StudentStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
