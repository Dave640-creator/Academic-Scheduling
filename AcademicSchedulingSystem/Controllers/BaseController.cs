using Microsoft.AspNetCore.Mvc;

namespace AcademicSchedulingSystem.Controllers;

public class BaseController : Controller
{
    protected string CurrentRole => HttpContext.Session.GetString("Role") ?? "Guest";
    protected string CurrentName => HttpContext.Session.GetString("FullName") ?? "Guest";
    protected bool IsLoggedIn => !string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Role"));

    protected IActionResult Guard(params string[] roles)
    {
        if (!IsLoggedIn) return RedirectToAction("Login", "Account");
        if (roles.Length > 0 && !roles.Contains(CurrentRole)) return RedirectToAction("Index", "Home");
        return null!;
    }
}
