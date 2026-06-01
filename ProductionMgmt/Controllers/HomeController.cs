using Microsoft.AspNetCore.Mvc;

namespace ProductionMgmt.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
