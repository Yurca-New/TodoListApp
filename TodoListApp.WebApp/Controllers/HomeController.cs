using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;
#pragma warning disable CA1515 // ASP.NET Core MVC discovers public controllers.

/// <summary>Serves the home, privacy, and error pages.</summary>
public class HomeController : Controller
#pragma warning restore CA1515
{
    /// <summary>Displays the home page.</summary>
    /// <returns>The home view.</returns>
    [Authorize]
    public IActionResult Index()
    {
        return this.View();
    }

    /// <summary>Displays the privacy page.</summary>
    /// <returns>The privacy view.</returns>
    public IActionResult Privacy()
    {
        return this.View();
    }

    /// <summary>Displays the error page.</summary>
    /// <returns>The error view.</returns>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}
