using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TennisApp.UI.Interfaces;
using TennisApp.UI.Models;
using TennisApp.UI.Services;

namespace TennisApp.UI.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IAccessTokenProvider _accessTokenProvider;
    public HomeController(ILogger<HomeController> logger, IAccessTokenProvider accessTokenProvider)
    {
        _logger = logger;
        _accessTokenProvider = accessTokenProvider;
    }

    public IActionResult Index()
    {

        _accessTokenProvider.GetAccessToken();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
