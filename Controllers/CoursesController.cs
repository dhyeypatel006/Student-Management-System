using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Student_Management_System.Data;
using Student_Management_System.Services;
using Student_Management_System.ViewModels;

namespace Student_Management_System.Controllers
{
    [Authorize(Roles = DbInitializer.AdminRoleName)]
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, string? statusFilter, CancellationToken cancellationToken)
        {
            var model = await _courseService.GetCoursesAsync(searchTerm, statusFilter, cancellationToken);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var course = await _courseService.GetCourseDetailsAsync(id, cancellationToken);
            if (course is null)
            {
                return NotFound();
            }

            return View(course);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CourseFormViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [Bind("CourseCode,Name,Department,Description,DurationMonths,Credits,MaxCapacity,IsActive")]
            CourseFormViewModel model,
            CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var result = await _courseService.CreateCourseAsync(model, cancellationToken);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Course \"{model.CourseCode.Trim().ToUpperInvariant()} — {model.Name.Trim()}\" created.";
                    return RedirectToAction(nameof(Details), new { id = result.Value });
                }

                ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to create course.");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var model = await _courseService.GetCourseForEditAsync(id, cancellationToken);
            if (model is null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,CourseCode,Name,Department,Description,DurationMonths,Credits,MaxCapacity,IsActive")]
            CourseFormViewModel model,
            CancellationToken cancellationToken)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var result = await _courseService.UpdateCourseAsync(model, cancellationToken);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Course \"{model.CourseCode.Trim().ToUpperInvariant()} — {model.Name.Trim()}\" updated.";
                    return RedirectToAction(nameof(Details), new { id = model.Id });
                }

                ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to update course.");
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AssignStudent(int courseId, int studentId, int? returnCourseId, CancellationToken cancellationToken)
        {
            var result = await _courseService.AssignStudentAsync(courseId, studentId, cancellationToken);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = result.Value;
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }

            return RedirectToAction(nameof(Details), new { id = returnCourseId ?? courseId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _courseService.DeleteCourseAsync(id, cancellationToken);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Deleted course {result.Value}.";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> VerifyCourseCode(string courseCode, int id = 0, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(courseCode))
            {
                return Json(true);
            }

            var isUnique = await _courseService.IsCourseCodeUniqueAsync(courseCode, id, cancellationToken);
            return Json(isUnique ? true : "This course code is already in use.");
        }
    }
}
