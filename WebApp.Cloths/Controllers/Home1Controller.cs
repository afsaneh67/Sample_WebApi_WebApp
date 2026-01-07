using Microsoft.AspNetCore.Mvc;

namespace WebApp.Cloths.Controllers
{
    public class Home1Controller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
