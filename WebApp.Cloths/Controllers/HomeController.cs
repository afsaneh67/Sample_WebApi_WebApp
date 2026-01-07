using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using WebApp.Cloths.Interfaces;
using WebApp.Cloths.Models;

namespace WebApp.Cloths.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICustomer _customer;
        public HomeController(ILogger<HomeController> logger, ICustomer customer)
        {
            _logger = logger;
            _customer = customer;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Index1()
        {

            var res = JsonConvert.DeserializeObject<List<GroupCloths>>(await _customer.GetAllGroup());
            return View(res);
        }
        [HttpGet]
        public IActionResult reg()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> reg(register model)
        {
            if (ModelState.IsValid)
            {
                var m = await _customer.RegisterNew(model);
            }

            return View(model);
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
}
