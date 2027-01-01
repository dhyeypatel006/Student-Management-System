using System.ComponentModel.DataAnnotations;

namespace Student_Management_System.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course code is required.")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Course code must be between 2 and 20 characters.")]
        [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Course code may only contain letters, numbers, and hyphens.")]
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
        public int DurationMonths { get; set; } = 6;

        [Required(ErrorMessage = "Credits are required.")]
        [Range(1, 20, ErrorMessage = "Credits must be between 1 and 20.")]
        public int Credits { get; set; } = 3;

        [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000 students.")]
        [Display(Name = "Max Capacity")]
        public int? MaxCapacity { get; set; } = 60;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation property: One course has many enrolled students.
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
