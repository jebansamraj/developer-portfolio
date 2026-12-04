using Microsoft.AspNetCore.Mvc;

namespace SamRoPortfolio.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
