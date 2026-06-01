using AcademicSchedulingSystem.Models;
using AcademicSchedulingSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace AcademicSchedulingSystem.Controllers;

public class AnnouncementsController : BaseController
{
    private readonly AppDataService _data;
    public AnnouncementsController(AppDataService data) => _data = data;

    public IActionResult Index()
    {
        var guard = Guard("Student", "Teacher", "Admin");
        if (guard != null) return guard;
        var role = CurrentRole;
        var items = _data.Announcements.Where(a => a.TargetRole == role || role == "Admin").OrderByDescending(x => x.PostedAt).ToList();
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var guard = Guard("Teacher");
        if (guard != null) return guard;
        return View();
    }

    [HttpPost]
    public IActionResult Create(Announcement model)
    {
        var guard = Guard("Teacher");
        if (guard != null) return guard;

        if (string.IsNullOrWhiteSpace(model.Title) || string.IsNullOrWhiteSpace(model.Message))
        {
            ViewBag.Error = "Please complete all fields.";
            return View(model);
        }

        _data.AddAnnouncement(model);
        return RedirectToAction("Index");
    }
}
