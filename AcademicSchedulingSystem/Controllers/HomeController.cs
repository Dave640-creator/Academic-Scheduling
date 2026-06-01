using AcademicSchedulingSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace AcademicSchedulingSystem.Controllers;

public class HomeController : BaseController
{
    private readonly AppDataService _data;
    public HomeController(AppDataService data) => _data = data;

    public IActionResult Index()
    {
        ViewBag.CurrentRole = CurrentRole;
        ViewBag.CurrentName = CurrentName;
        ViewBag.TotalSchedules = _data.Schedules.Count;
        ViewBag.TotalConflicts = _data.Schedules.Count(x => x.HasConflict);
        ViewBag.TotalRooms = _data.Rooms.Count;
        ViewBag.TotalInstructors = _data.Instructors.Count;
        ViewBag.TotalAnnouncements = _data.Announcements.Count;
        return View();
    }
}
