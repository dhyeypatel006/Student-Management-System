using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Student_Management_System.Data;
using Student_Management_System.Models;
using Student_Management_System.ViewModels;

namespace Student_Management_System.Services
{
    public interface ICourseService
    {
        Task<CourseIndexViewModel> GetCoursesAsync(string? searchTerm, string? statusFilter, CancellationToken cancellationToken = default);
        Task<CourseDetailsViewModel?> GetCourseDetailsAsync(int id, CancellationToken cancellationToken = default);
        Task<CourseFormViewModel?> GetCourseForEditAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> IsCourseCodeUniqueAsync(string courseCode, int excludeCourseId = 0, CancellationToken cancellationToken = default);
        Task<ServiceResult<int>> CreateCourseAsync(CourseFormViewModel model, CancellationToken cancellationToken = default);
        Task<ServiceResult> UpdateCourseAsync(CourseFormViewModel model, CancellationToken cancellationToken = default);
        Task<ServiceResult<string>> AssignStudentAsync(int courseId, int studentId, CancellationToken cancellationToken = default);
        Task<ServiceResult<string>> DeleteCourseAsync(int id, CancellationToken cancellationToken = default);
    }

    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<CourseService> _logger;

        public CourseService(ApplicationDbContext db, ILogger<CourseService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<CourseIndexViewModel> GetCoursesAsync(
            string? searchTerm,
            string? statusFilter,
            CancellationToken cancellationToken = default)
        {
            searchTerm = searchTerm?.Trim();
            statusFilter = statusFilter?.Trim().ToLowerInvariant();

            var query = _db.Courses.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLowerInvariant();
                query = query.Where(c =>
                    c.CourseCode.ToLower().Contains(term) ||
                    c.Name.ToLower().Contains(term) ||
                    c.Department.ToLower().Contains(term));
            }

            if (statusFilter == "active")
            {
                query = query.Where(c => c.IsActive);
            }
            else if (statusFilter == "inactive")
            {
                query = query.Where(c => !c.IsActive);
            }

            var courses = await query
                .OrderByDescending(c => c.IsActive)
                .ThenBy(c => c.CourseCode)
                .Select(c => new CourseListItemViewModel
                {
                    Id = c.Id,
                    CourseCode = c.CourseCode,
                    Name = c.Name,
                    Department = c.Department,
                    Description = c.Description,
                    DurationMonths = c.DurationMonths,
                    Credits = c.Credits,
                    MaxCapacity = c.MaxCapacity,
                    IsActive = c.IsActive,
                    StudentCount = c.Students.Count,
                    ActiveStudentCount = c.Students.Count(s => s.Status == StudentStatus.Active)
                })
                .ToListAsync(cancellationToken);

            var totalCourses = await _db.Courses.AsNoTracking().CountAsync(cancellationToken);
            var activeCourses = await _db.Courses.AsNoTracking().CountAsync(c => c.IsActive, cancellationToken);
            var totalEnrolled = await _db.Students.AsNoTracking().CountAsync(cancellationToken);

            return new CourseIndexViewModel
            {
                Courses = courses,
                SearchTerm = searchTerm,
                StatusFilter = statusFilter,
                TotalCourses = totalCourses,
                ActiveCourses = activeCourses,
                TotalEnrolledStudents = totalEnrolled
            };
        }

        public async Task<CourseDetailsViewModel?> GetCourseDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            var course = await _db.Courses
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (course is null)
            {
                return null;
            }

            var enrolled = await _db.Students
                .AsNoTracking()
                .Where(s => s.CourseId == id)
                .OrderBy(s => s.FullName)
                .Select(s => new StudentListItemViewModel
                {
                    Id = s.Id,
                    StudentCode = s.StudentCode,
                    FullName = s.FullName,
                    Email = s.Email,
                    PhoneNumber = s.PhoneNumber,
                    Gender = s.Gender,
                    CourseId = s.CourseId,
                    CourseCode = course.CourseCode,
                    CourseName = course.Name,
                    AdmissionDate = s.AdmissionDate,
                    Status = s.Status
                })
                .ToListAsync(cancellationToken);

            var assignable = await _db.Students
                .AsNoTracking()
                .Include(s => s.Course)
                .Where(s => s.CourseId != id)
                .OrderBy(s => s.FullName)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.StudentCode} — {s.FullName} (currently: {(s.Course != null ? s.Course.CourseCode : "None")})"
                })
                .ToListAsync(cancellationToken);

            var otherCourses = await _db.Courses
                .AsNoTracking()
                .Where(c => c.Id != id)
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.CourseCode} — {c.Name}"
                })
                .ToListAsync(cancellationToken);

            return new CourseDetailsViewModel
            {
                Id = course.Id,
                CourseCode = course.CourseCode,
                Name = course.Name,
                Department = course.Department,
                Description = course.Description,
                DurationMonths = course.DurationMonths,
                Credits = course.Credits,
                MaxCapacity = course.MaxCapacity,
                IsActive = course.IsActive,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt,
                EnrolledStudents = enrolled,
                AssignableStudents = assignable,
                OtherCourseOptions = otherCourses
            };
        }

        public async Task<CourseFormViewModel?> GetCourseForEditAsync(int id, CancellationToken cancellationToken = default)
        {
            var course = await _db.Courses
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (course is null)
            {
                return null;
            }

            return new CourseFormViewModel
            {
                Id = course.Id,
                CourseCode = course.CourseCode,
                Name = course.Name,
                Department = course.Department,
                Description = course.Description,
                DurationMonths = course.DurationMonths,
                Credits = course.Credits,
                MaxCapacity = course.MaxCapacity,
                IsActive = course.IsActive
            };
        }

        public async Task<bool> IsCourseCodeUniqueAsync(string courseCode, int excludeCourseId = 0, CancellationToken cancellationToken = default)
        {
            var normalized = courseCode.Trim().ToUpperInvariant();
            return !await _db.Courses
                .AsNoTracking()
                .AnyAsync(c => c.CourseCode.ToUpper() == normalized && c.Id != excludeCourseId, cancellationToken);
        }

        public async Task<ServiceResult<int>> CreateCourseAsync(CourseFormViewModel model, CancellationToken cancellationToken = default)
        {
            var normalizedCode = model.CourseCode.Trim().ToUpperInvariant();
            if (!await IsCourseCodeUniqueAsync(normalizedCode, 0, cancellationToken))
            {
                return ServiceResult<int>.Fail("This course code is already in use.");
            }

            var course = new Course
            {
                CourseCode = normalizedCode,
                Name = model.Name.Trim(),
                Department = model.Department.Trim(),
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
                DurationMonths = model.DurationMonths,
                Credits = model.Credits,
                MaxCapacity = model.MaxCapacity,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                _db.Courses.Add(course);
                await _db.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Created course {CourseCode} — {Name}.", course.CourseCode, course.Name);
                return ServiceResult<int>.Ok(course.Id);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogWarning(ex, "Database constraint violation while creating course {CourseCode}.", normalizedCode);
                return ServiceResult<int>.Fail("A course with that code already exists.");
            }
        }

        public async Task<ServiceResult> UpdateCourseAsync(CourseFormViewModel model, CancellationToken cancellationToken = default)
        {
            var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == model.Id, cancellationToken);
            if (course is null)
            {
                return ServiceResult.Fail("Course not found.");
            }

            var normalizedCode = model.CourseCode.Trim().ToUpperInvariant();
            if (!await IsCourseCodeUniqueAsync(normalizedCode, model.Id, cancellationToken))
            {
                return ServiceResult.Fail("This course code is already in use.");
            }

            course.CourseCode = normalizedCode;
            course.Name = model.Name.Trim();
            course.Department = model.Department.Trim();
            course.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
            course.DurationMonths = model.DurationMonths;
            course.Credits = model.Credits;
            course.MaxCapacity = model.MaxCapacity;
            course.IsActive = model.IsActive;
            course.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Updated course {CourseCode}.", course.CourseCode);
                return ServiceResult.Ok();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogWarning(ex, "Database constraint violation while updating course {Id}.", model.Id);
                return ServiceResult.Fail("Unable to update course because that course code already exists.");
            }
        }

        public async Task<ServiceResult<string>> AssignStudentAsync(int courseId, int studentId, CancellationToken cancellationToken = default)
        {
            var course = await _db.Courses
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);

            if (course is null)
            {
                return ServiceResult<string>.Fail("Target course not found.");
            }

            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
            if (student is null)
            {
                return ServiceResult<string>.Fail("Selected student not found.");
            }

            if (student.CourseId == courseId)
            {
                return ServiceResult<string>.Fail($"{student.FullName} is already enrolled in {course.Name}.");
            }

            if (course.MaxCapacity.HasValue && course.Students.Count >= course.MaxCapacity.Value)
            {
                return ServiceResult<string>.Fail($"{course.Name} has reached its maximum capacity of {course.MaxCapacity.Value} students.");
            }

            student.CourseId = courseId;
            student.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Assigned student {StudentCode} to course {CourseCode}.", student.StudentCode, course.CourseCode);
            return ServiceResult<string>.Ok($"{student.FullName} has been assigned to {course.CourseCode} — {course.Name}.");
        }

        public async Task<ServiceResult<string>> DeleteCourseAsync(int id, CancellationToken cancellationToken = default)
        {
            var course = await _db.Courses
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (course is null)
            {
                return ServiceResult<string>.Fail("Course not found or was already deleted.");
            }

            if (course.Students.Count > 0)
            {
                return ServiceResult<string>.Fail(
                    $"Cannot delete \"{course.Name}\" because {course.Students.Count} student(s) are currently enrolled. Reassign or remove them first.");
            }

            var label = $"{course.CourseCode} — {course.Name}";
            _db.Courses.Remove(course);
            await _db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Deleted course {Label}.", label);
            return ServiceResult<string>.Ok(label);
        }
    }
}
