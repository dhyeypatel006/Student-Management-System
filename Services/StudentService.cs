using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Student_Management_System.Data;
using Student_Management_System.Models;
using Student_Management_System.ViewModels;

namespace Student_Management_System.Services
{
    public interface IStudentService
    {
        Task<StudentIndexViewModel> GetStudentsAsync(
            string? searchTerm,
            int? courseId,
            StudentStatus? status,
            string? sortOrder,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<StudentDetailsViewModel?> GetStudentDetailsAsync(int id, CancellationToken cancellationToken = default);
        Task<StudentFormViewModel?> GetStudentForEditAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<SelectListItem>> GetCourseOptionsAsync(int? selectedCourseId = null, bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<bool> IsEmailUniqueAsync(string email, int excludeStudentId = 0, CancellationToken cancellationToken = default);
        Task<ServiceResult<int>> CreateStudentAsync(StudentFormViewModel model, CancellationToken cancellationToken = default);
        Task<ServiceResult> UpdateStudentAsync(StudentFormViewModel model, CancellationToken cancellationToken = default);
        Task<ServiceResult<string>> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<string>> DeleteStudentAsync(int id, CancellationToken cancellationToken = default);
        Task<byte[]> ExportStudentsCsvAsync(string? searchTerm, int? courseId, StudentStatus? status, CancellationToken cancellationToken = default);
    }

    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<StudentService> _logger;

        public StudentService(ApplicationDbContext db, ILogger<StudentService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<StudentIndexViewModel> GetStudentsAsync(
            string? searchTerm,
            int? courseId,
            StudentStatus? status,
            string? sortOrder,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            pageSize = pageSize is 5 or 10 or 25 or 50 ? pageSize : 10;
            sortOrder = string.IsNullOrWhiteSpace(sortOrder) ? "newest" : sortOrder.Trim().ToLowerInvariant();
            searchTerm = searchTerm?.Trim();

            var query = BuildFilteredQuery(searchTerm, courseId, status);

            query = sortOrder switch
            {
                "name_asc" => query.OrderBy(s => s.FullName),
                "name_desc" => query.OrderByDescending(s => s.FullName),
                "code_asc" => query.OrderBy(s => s.StudentCode),
                "code_desc" => query.OrderByDescending(s => s.StudentCode),
                "admission_asc" => query.OrderBy(s => s.AdmissionDate).ThenBy(s => s.Id),
                "admission_desc" => query.OrderByDescending(s => s.AdmissionDate).ThenByDescending(s => s.Id),
                _ => query.OrderByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id)
            };

            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            var safePage = Math.Clamp(page, 1, totalPages);

            var items = await query
                .Skip((safePage - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new StudentListItemViewModel
                {
                    Id = s.Id,
                    StudentCode = s.StudentCode,
                    FullName = s.FullName,
                    Email = s.Email,
                    PhoneNumber = s.PhoneNumber,
                    Gender = s.Gender,
                    CourseId = s.CourseId,
                    CourseCode = s.Course != null ? s.Course.CourseCode : "—",
                    CourseName = s.Course != null ? s.Course.Name : "Unassigned",
                    AdmissionDate = s.AdmissionDate,
                    Status = s.Status
                })
                .ToListAsync(cancellationToken);

            var overallCounts = await _db.Students
                .AsNoTracking()
                .GroupBy(s => s.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            var activeTotal = overallCounts.FirstOrDefault(x => x.Status == StudentStatus.Active)?.Count ?? 0;
            var inactiveTotal = overallCounts.FirstOrDefault(x => x.Status == StudentStatus.Inactive)?.Count ?? 0;

            return new StudentIndexViewModel
            {
                Students = new PaginatedList<StudentListItemViewModel>(items, totalCount, safePage, pageSize),
                SearchTerm = searchTerm,
                CourseId = courseId,
                Status = status,
                SortOrder = sortOrder,
                PageSize = pageSize,
                CourseOptions = await GetCourseOptionsAsync(courseId, activeOnly: false, cancellationToken),
                TotalStudentsCount = activeTotal + inactiveTotal,
                ActiveStudentsCount = activeTotal,
                InactiveStudentsCount = inactiveTotal
            };
        }

        public async Task<StudentDetailsViewModel?> GetStudentDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            var student = await _db.Students
                .AsNoTracking()
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

            if (student is null)
            {
                return null;
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - student.DateOfBirth.Year;
            if (student.DateOfBirth > today.AddYears(-age))
            {
                age--;
            }

            return new StudentDetailsViewModel
            {
                Id = student.Id,
                StudentCode = student.StudentCode,
                FullName = student.FullName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                Gender = student.Gender,
                DateOfBirth = student.DateOfBirth,
                Age = age,
                Address = student.Address,
                CourseId = student.CourseId,
                CourseCode = student.Course?.CourseCode ?? "—",
                CourseName = student.Course?.Name ?? "Unassigned",
                CourseDepartment = student.Course?.Department ?? "—",
                CourseDurationMonths = student.Course?.DurationMonths ?? 0,
                CourseCredits = student.Course?.Credits ?? 0,
                AdmissionDate = student.AdmissionDate,
                Status = student.Status,
                CreatedAt = student.CreatedAt,
                UpdatedAt = student.UpdatedAt
            };
        }

        public async Task<StudentFormViewModel?> GetStudentForEditAsync(int id, CancellationToken cancellationToken = default)
        {
            var student = await _db.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

            if (student is null)
            {
                return null;
            }

            return new StudentFormViewModel
            {
                Id = student.Id,
                StudentCode = student.StudentCode,
                FullName = student.FullName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                Gender = student.Gender,
                DateOfBirth = student.DateOfBirth,
                Address = student.Address,
                CourseId = student.CourseId,
                AdmissionDate = student.AdmissionDate,
                Status = student.Status,
                CourseOptions = await GetCourseOptionsAsync(student.CourseId, activeOnly: false, cancellationToken)
            };
        }

        public async Task<IReadOnlyList<SelectListItem>> GetCourseOptionsAsync(
            int? selectedCourseId = null,
            bool activeOnly = false,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Courses.AsNoTracking();
            if (activeOnly)
            {
                query = query.Where(c => c.IsActive || (selectedCourseId.HasValue && c.Id == selectedCourseId.Value));
            }

            return await query
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.CourseCode} — {c.Name}" + (c.IsActive ? string.Empty : " (Inactive)"),
                    Selected = selectedCourseId.HasValue && c.Id == selectedCourseId.Value
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int excludeStudentId = 0, CancellationToken cancellationToken = default)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            return !await _db.Students
                .AsNoTracking()
                .AnyAsync(s => s.Email.ToLower() == normalizedEmail && s.Id != excludeStudentId, cancellationToken);
        }

        public async Task<ServiceResult<int>> CreateStudentAsync(StudentFormViewModel model, CancellationToken cancellationToken = default)
        {
            var normalizedEmail = model.Email.Trim().ToLowerInvariant();
            if (!await IsEmailUniqueAsync(normalizedEmail, 0, cancellationToken))
            {
                return ServiceResult<int>.Fail("This email address is already registered to another student.");
            }

            var courseExists = await _db.Courses
                .AsNoTracking()
                .AnyAsync(c => c.Id == model.CourseId!.Value, cancellationToken);
            if (!courseExists)
            {
                return ServiceResult<int>.Fail("The selected course does not exist.");
            }

            try
            {
                var nextSequence = await DbInitializer.GetNextStudentSequenceValueAsync(_db);
                var admissionDate = model.AdmissionDate!.Value;
                var student = new Student
                {
                    StudentCode = $"STU-{admissionDate.Year}-{nextSequence:D4}",
                    FullName = model.FullName.Trim(),
                    Email = normalizedEmail,
                    PhoneNumber = model.PhoneNumber.Trim(),
                    Gender = model.Gender!.Value,
                    DateOfBirth = model.DateOfBirth!.Value,
                    Address = model.Address.Trim(),
                    CourseId = model.CourseId!.Value,
                    AdmissionDate = admissionDate,
                    Status = model.Status,
                    CreatedAt = DateTime.UtcNow
                };

                _db.Students.Add(student);
                await _db.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Created student {StudentCode} ({Email}).", student.StudentCode, student.Email);
                return ServiceResult<int>.Ok(student.Id);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogWarning(ex, "Database constraint violation while creating student {Email}.", normalizedEmail);
                return ServiceResult<int>.Fail("A student with this email address or ID already exists.");
            }
        }

        public async Task<ServiceResult> UpdateStudentAsync(StudentFormViewModel model, CancellationToken cancellationToken = default)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == model.Id, cancellationToken);
            if (student is null)
            {
                return ServiceResult.Fail("Student record not found.");
            }

            var normalizedEmail = model.Email.Trim().ToLowerInvariant();
            if (!await IsEmailUniqueAsync(normalizedEmail, model.Id, cancellationToken))
            {
                return ServiceResult.Fail("This email address is already registered to another student.");
            }

            var courseExists = await _db.Courses
                .AsNoTracking()
                .AnyAsync(c => c.Id == model.CourseId!.Value, cancellationToken);
            if (!courseExists)
            {
                return ServiceResult.Fail("The selected course does not exist.");
            }

            student.FullName = model.FullName.Trim();
            student.Email = normalizedEmail;
            student.PhoneNumber = model.PhoneNumber.Trim();
            student.Gender = model.Gender!.Value;
            student.DateOfBirth = model.DateOfBirth!.Value;
            student.Address = model.Address.Trim();
            student.CourseId = model.CourseId!.Value;
            student.AdmissionDate = model.AdmissionDate!.Value;
            student.Status = model.Status;
            student.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Updated student {StudentCode}.", student.StudentCode);
                return ServiceResult.Ok();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogWarning(ex, "Database constraint violation while updating student {Id}.", model.Id);
                return ServiceResult.Fail("Unable to save changes because that email address is already in use.");
            }
        }

        public async Task<ServiceResult<string>> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
            if (student is null)
            {
                return ServiceResult<string>.Fail("Student record not found.");
            }

            student.Status = student.Status == StudentStatus.Active
                ? StudentStatus.Inactive
                : StudentStatus.Active;
            student.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(cancellationToken);
            return ServiceResult<string>.Ok($"{student.FullName} is now marked as {student.Status}.");
        }

        public async Task<ServiceResult<string>> DeleteStudentAsync(int id, CancellationToken cancellationToken = default)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
            if (student is null)
            {
                return ServiceResult<string>.Fail("Student record not found or was already deleted.");
            }

            var displayLabel = $"{student.FullName} ({student.StudentCode})";
            _db.Students.Remove(student);
            await _db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Deleted student {DisplayLabel}.", displayLabel);
            return ServiceResult<string>.Ok(displayLabel);
        }

        public async Task<byte[]> ExportStudentsCsvAsync(
            string? searchTerm,
            int? courseId,
            StudentStatus? status,
            CancellationToken cancellationToken = default)
        {
            var students = await BuildFilteredQuery(searchTerm?.Trim(), courseId, status)
                .OrderBy(s => s.StudentCode)
                .Select(s => new
                {
                    s.StudentCode,
                    s.FullName,
                    s.Email,
                    s.PhoneNumber,
                    s.Gender,
                    s.DateOfBirth,
                    s.Address,
                    CourseCode = s.Course != null ? s.Course.CourseCode : "",
                    CourseName = s.Course != null ? s.Course.Name : "",
                    s.AdmissionDate,
                    s.Status
                })
                .ToListAsync(cancellationToken);

            var sb = new StringBuilder();
            sb.AppendLine("Student ID,Full Name,Email,Phone Number,Gender,Date of Birth,Address,Course Code,Course Name,Admission Date,Status");

            foreach (var s in students)
            {
                sb.AppendLine(string.Join(",",
                    CsvCell(s.StudentCode),
                    CsvCell(s.FullName),
                    CsvCell(s.Email),
                    CsvCell(s.PhoneNumber),
                    CsvCell(s.Gender.ToString()),
                    CsvCell(s.DateOfBirth.ToString("yyyy-MM-dd")),
                    CsvCell(s.Address),
                    CsvCell(s.CourseCode),
                    CsvCell(s.CourseName),
                    CsvCell(s.AdmissionDate.ToString("yyyy-MM-dd")),
                    CsvCell(s.Status.ToString())));
            }

            return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        }

        private IQueryable<Student> BuildFilteredQuery(string? searchTerm, int? courseId, StudentStatus? status)
        {
            var query = _db.Students
                .AsNoTracking()
                .Include(s => s.Course)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLowerInvariant();
                query = query.Where(s =>
                    s.FullName.ToLower().Contains(term) ||
                    s.Email.ToLower().Contains(term) ||
                    s.StudentCode.ToLower().Contains(term) ||
                    s.PhoneNumber.ToLower().Contains(term));
            }

            if (courseId.HasValue && courseId.Value > 0)
            {
                query = query.Where(s => s.CourseId == courseId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(s => s.Status == status.Value);
            }

            return query;
        }

        private static string CsvCell(string? value)
        {
            var safe = value ?? string.Empty;
            // Neutralize CSV formula injection in spreadsheet tools.
            if (safe.Length > 0 && (safe[0] is '=' or '+' or '-' or '@' or '\t' or '\r'))
            {
                safe = "'" + safe;
            }
            return $"\"{safe.Replace("\"", "\"\"")}\"";
        }
    }
}
