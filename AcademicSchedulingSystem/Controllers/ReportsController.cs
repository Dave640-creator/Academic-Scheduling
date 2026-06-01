using AcademicSchedulingSystem.Models;
using AcademicSchedulingSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace AcademicSchedulingSystem.Controllers;

public class ReportsController : BaseController
{
    private readonly AppDataService _data;
    public ReportsController(AppDataService data) => _data = data;

    public IActionResult Index()
    {
        var guard = Guard("Admin", "Teacher");
        if (guard != null) return guard;
        return View(_data.Reports);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var guard = Guard("Teacher");
        if (guard != null) return guard;
        return View();
    }

    [HttpPost]
    public IActionResult Create(string reportType, string filter)
    {
        var guard = Guard("Teacher");
        if (guard != null) return guard;

        var summary = reportType switch
        {
            "Conflicts" => $"{_data.Schedules.Count(x => x.HasConflict)} conflict record(s) found.",
            "Rooms" => $"{_data.Rooms.Count} room record(s) available.",
            _ => $"{_data.Schedules.Count} schedule record(s) included."
        };

        _data.AddReport(new ReportItem
        {
            ReportType = reportType,
            Filter = string.IsNullOrWhiteSpace(filter) ? "All" : filter,
            Summary = summary
        });

        return RedirectToAction("Index");
    }
}
