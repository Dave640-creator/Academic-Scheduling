using AcademicSchedulingSystem.Models;
using AcademicSchedulingSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace AcademicSchedulingSystem.Controllers;

public class AccountController : BaseController
{
    private readonly AppDataService _data;
    public AccountController(AppDataService data) => _data = data;

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        var user = _data.ValidateUser(email, password);
        if (user is null)
        {
            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        HttpContext.Session.SetString("Role", user.Role);
        HttpContext.Session.SetString("FullName", user.FullName);
        HttpContext.Session.SetString("Email", user.Email);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public IActionResult Register(User model, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(model.FullName) || string.IsNullOrWhiteSpace(model.Email) ||
            string.IsNullOrWhiteSpace(model.Password) || string.IsNullOrWhiteSpace(confirmPassword))
        {
            ViewBag.Error = "Please fill in all required fields.";
            return View(model);
        }

        if (model.Password != confirmPassword)
        {
            ViewBag.Error = "Passwords do not match.";
            return View(model);
        }

        if (_data.EmailExists(model.Email))
        {
            ViewBag.Error = "Email already exists.";
            return View(model);
        }

        _data.AddUser(model);
        return RedirectToAction("Login");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
