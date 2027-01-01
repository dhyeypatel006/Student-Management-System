using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Student_Management_System.Data;
using Student_Management_System.Models;
using Student_Management_System.Services;
using Student_Management_System.ViewModels;

namespace Student_Management_System.Controllers
{
    [Authorize(Roles = DbInitializer.AdminRoleName)]
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchTerm,
            int? courseId,
            StudentStatus? status,
            string? sortOrder,
            int page = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var model = await _studentService.GetStudentsAsync(
                searchTerm, courseId, status, sortOrder, page, pageSize, cancellationToken);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var student = await _studentService.GetStudentDetailsAsync(id, cancellationToken);
            if (student is null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? courseId, CancellationToken cancellationToken)
        {
            var model = new StudentFormViewModel
            {
                CourseId = courseId,
                AdmissionDate = DateOnly.FromDateTime(DateTime.Today),
                Status = StudentStatus.Active,
                CourseOptions = await _studentService.GetCourseOptionsAsync(courseId, activeOnly: true, cancellationToken)
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [Bind("FullName,Email,PhoneNumber,Gender,DateOfBirth,Address,CourseId,AdmissionDate,Status")]
            StudentFormViewModel model,
            CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var result = await _studentService.CreateStudentAsync(model, cancellationToken);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Student \"{model.FullName.Trim()}\" has been registered successfully.";
                    return RedirectToAction(nameof(Details), new { id = result.Value });
                }

                ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to register student.");
            }

            model.CourseOptions = await _studentService.GetCourseOptionsAsync(model.CourseId, activeOnly: true, cancellationToken);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var model = await _studentService.GetStudentForEditAsync(id, cancellationToken);
            if (model is null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,FullName,Email,PhoneNumber,Gender,DateOfBirth,Address,CourseId,AdmissionDate,Status")]
            StudentFormViewModel model,
            CancellationToken cancellationToken)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var result = await _studentService.UpdateStudentAsync(model, cancellationToken);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Student \"{model.FullName.Trim()}\" has been updated.";
                    return RedirectToAction(nameof(Details), new { id = model.Id });
                }

                ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to update student.");
            }

            var existing = await _studentService.GetStudentForEditAsync(id, cancellationToken);
            model.StudentCode = existing?.StudentCode;
            model.CourseOptions = await _studentService.GetCourseOptionsAsync(model.CourseId, activeOnly: false, cancellationToken);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, string? returnUrl, CancellationToken cancellationToken)
        {
            var result = await _studentService.ToggleStatusAsync(id, cancellationToken);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = result.Value;
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _studentService.DeleteStudentAsync(id, cancellationToken);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Removed student {result.Value}.";
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Export(
            string? searchTerm,
            int? courseId,
            StudentStatus? status,
            CancellationToken cancellationToken)
        {
            var csvBytes = await _studentService.ExportStudentsCsvAsync(searchTerm, courseId, status, cancellationToken);
            var fileName = $"students-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv";
            return File(csvBytes, "text/csv; charset=utf-8", fileName);
        }

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> VerifyEmail(string email, int id = 0, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Json(true);
            }

            var isUnique = await _studentService.IsEmailUniqueAsync(email, id, cancellationToken);
            return Json(isUnique ? true : "This email address is already registered to another student.");
        }
    }
}
