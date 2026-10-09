using Microsoft.AspNetCore.Mvc;

namespace COMP2139_ICE.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult About() => View();
    public IActionResult Error() => View();
}
