using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WokhaConflictPortal.Data;
using WokhaConflictPortal.Models;
using WokhaConflictPortal.ViewModels;

namespace WokhaConflictPortal.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await BuildDashboard());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "NewReport")] ConflictReport newReport)
    {
        if (!ModelState.IsValid)
        {
            var dashboard = await BuildDashboard();
            dashboard.NewReport = newReport;
            return View("Index", dashboard);
        }

        newReport.ReportedAt = newReport.ReportedAt == default ? DateTime.Now : newReport.ReportedAt;
        _db.ConflictReports.Add(newReport);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Report saved and added to the Wokha monitoring map.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<DashboardViewModel> BuildDashboard()
    {
        var reports = await _db.ConflictReports
            .OrderByDescending(report => report.ReportedAt)
            .ToListAsync();

        return new DashboardViewModel
        {
            Reports = reports,
            NewReport = new ConflictReport
            {
                ReportedAt = DateTime.Now,
                Latitude = 26.0982,
                Longitude = 94.2584,
                IncidentType = IncidentType.ElephantSighting,
                Severity = SeverityLevel.Medium
            }
        };
    }
}
