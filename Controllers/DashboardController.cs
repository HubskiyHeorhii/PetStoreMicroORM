using Microsoft.AspNetCore.Mvc;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Controllers;

public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var dashboard = await _dashboardService.GetDashboardAsync();
            return View(dashboard);
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] =
                "Не вдалося завантажити статистику головної панелі.";

            return View();
        }
    }
}
