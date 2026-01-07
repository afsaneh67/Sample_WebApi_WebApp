using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.Cloths.Interfaces;
using WebApp.Cloths.Models;
using System.Net;
using NuGet.Common;

namespace WebApp.Cloths.Controllers
{
    public class LoginController : Controller
    {
        private readonly ICustomer _customer;
        private readonly IHttpContextAccessor _context;
        public LoginController(ICustomer customer, IHttpContextAccessor context)
        {
            _customer = customer;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            TempData["success"] = null;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(register model)
        {
            if (!ModelState.IsValid) return View(model);
            var res = await _customer.RegisterNew(model);
            if (res.Result)
            {
                TempData["success"] = "true";
                return View();
            }
            else
            {
                TempData["success"] = "false";
                ModelState.AddModelError("", res.Message);
                return View(model);
            }

        }

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            TempData["success"] = null;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var res = await _customer.Login(model);
            if (res!=null)
            {


                var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
                identity.AddClaim(new Claim(ClaimTypes.Name, res.Mob));
            identity.AddClaim(new Claim(ClaimTypes.Role, res.Role));
            identity.AddClaim(new Claim("JwtSetting", res.jwtsetting));

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            TempData["success"] = "true";
            return RedirectToAction("index", "Home");
        }
            else
            {
                TempData["success"] = "false";
                ModelState.AddModelError("", "اطلاعات کاربری درست نمی باشد");
                return View(model);
    }

}


        [HttpGet]
        public async Task<IActionResult> Login1()
        {
            //return View();


            var token = await _customer.GetToken();

            //var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
            //identity.AddClaim(new Claim(ClaimTypes.Name, token));
            //identity.AddClaim(new Claim(ClaimTypes.Role, "admin"));
            //identity.AddClaim(new Claim("JwtSetting", token));

            //var principal = new ClaimsPrincipal(identity);

            //await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
            identity.AddClaim(new Claim(ClaimTypes.Name, token));
            //identity.AddClaim(new Claim(ClaimTypes.Role, customer.Role));
            identity.AddClaim(new Claim("JwtSetting", token));

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            //return Redirect("AllVilas1");



            //var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
            //identity.AddClaim(new Claim(ClaimTypes.Name, token));
            //identity.AddClaim(new Claim("JwtSetting", token));
            //var priciple = new ClaimsPrincipal(identity);
            //await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, priciple);

            return Redirect("GetAllGroups");

        }
        [HttpGet]
        public async Task<IActionResult> GetAllGroups()
        {
            var claim = _context.HttpContext.User.Claims.ToList();

            //var model = new List<GroupCloths>();
            var token = _context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == "JwtSetting").Value;
           var model = await _customer.GetAllGroup();
            if (claim.Count < 1) { return Content(""); }
            else return Content("afi:" + _context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name).Value);
        }
    }
}
