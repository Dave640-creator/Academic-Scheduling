using AcademicSchedulingSystem.Models;
using AcademicSchedulingSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace AcademicSchedulingSystem.Controllers;

public class ScheduleController : BaseController
{
    private readonly AppDataService _data;
    public ScheduleController(AppDataService data) => _data = data;

    public IActionResult Index()
    {
        var guard = Guard("Student", "Teacher", "Admin");
        if (guard != null) return guard;
        return View(_data.Schedules.OrderBy(x => x.Day).ThenBy(x => x.StartTime).ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        var guard = Guard("Admin");
        if (guard != null) return guard;
        ViewBag.Rooms = _data.Rooms.Where(r => r.Status != "Maintenance").ToList();
        ViewBag.Instructors = _data.Instructors.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(ScheduleItem model)
    {
        var guard = Guard("Admin");
        if (guard != null) return guard;

        if (string.IsNullOrWhiteSpace(model.Subject) || string.IsNullOrWhiteSpace(model.Instructor) ||
            string.IsNullOrWhiteSpace(model.Room) || string.IsNullOrWhiteSpace(model.Day) ||
            string.IsNullOrWhiteSpace(model.StartTime) || string.IsNullOrWhiteSpace(model.EndTime))
        {
            ViewBag.Error = "Please fill in all required fields.";
            ViewBag.Rooms = _data.Rooms.Where(r => r.Status != "Maintenance").ToList();
            ViewBag.Instructors = _data.Instructors.ToList();
            return View(model);
        }

        _data.AddSchedule(model);
        return RedirectToAction("Index");
    }

    public IActionResult DetectConflicts()
    {
        var guard = Guard("Admin");
        if (guard != null) return guard;
        _data.RecalculateConflicts();
        return View("Conflicts", _data.Schedules.Where(x => x.HasConflict).ToList());
    }
}
