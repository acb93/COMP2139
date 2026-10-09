using Microsoft.AspNetCore.Mvc;

namespace COMP2139.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult About() => View();
    public IActionResult Error() => View();
}
