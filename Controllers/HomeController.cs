using Microsoft.AspNetCore.Mvc;

namespace BookStoreMvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult AccessDenied() => View();
}
