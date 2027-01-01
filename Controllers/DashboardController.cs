using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Student_Management_System.Data;
using Student_Management_System.Services;

namespace Student_Management_System.Controllers
{
    [Authorize(Roles = DbInitializer.AdminRoleName)]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var viewModel = await _dashboardService.GetDashboardDataAsync(cancellationToken);
            return View(viewModel);
        }
    }
}
