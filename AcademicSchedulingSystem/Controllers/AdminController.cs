using AcademicSchedulingSystem.Models;
using AcademicSchedulingSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace AcademicSchedulingSystem.Controllers;

public class AdminController : BaseController
{
    private readonly AppDataService _data;
    public AdminController(AppDataService data) => _data = data;

    public IActionResult Instructors()
    {
        var guard = Guard("Admin");
        if (guard != null) return guard;
        return View(_data.Instructors);
    }

    [HttpGet]
    public IActionResult AddInstructor()
    {
        var guard = Guard("Admin");
        if (guard != null) return guard;
        return View();
    }

    [HttpPost]
    public IActionResult AddInstructor(Instructor model)
    {
        var guard = Guard("Admin");
        if (guard != null) return guard;

        if (string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.Department))
        {
            ViewBag.Error = "Please fill in all required fields.";
            return View(model);
        }

        if (_data.Instructors.Any(x => x.Name.Equals(model.Name, StringComparison.OrdinalIgnoreCase)))
        {
            ViewBag.Error = "Instructor already exists.";
            return View(model);
        }

        _data.AddInstructor(model);
        return RedirectToAction("Instructors");
    }

    public IActionResult Rooms()
    {
        var guard = Guard("Admin");
        if (guard != null) return guard;
        return View(_data.Rooms);
    }

    [HttpGet]
    public IActionResult AddRoom()
    {
        var guard = Guard("Admin");
        if (guard != null) return guard;
        return View();
    }

    [HttpPost]
    public IActionResult AddRoom(Room model)
    {
        var guard = Guard("Admin");
        if (guard != null) return guard;

        if (string.IsNullOrWhiteSpace(model.Name) || model.Capacity <= 0 || string.IsNullOrWhiteSpace(model.Type))
        {
            ViewBag.Error = "Please fill in all required fields.";
            return View(model);
        }

        if (_data.Rooms.Any(x => x.Name.Equals(model.Name, StringComparison.OrdinalIgnoreCase)))
        {
            ViewBag.Error = "Room already exists.";
            return View(model);
        }

        _data.AddRoom(model);
        return RedirectToAction("Rooms");
    }
}
