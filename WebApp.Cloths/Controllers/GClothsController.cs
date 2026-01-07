using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NuGet.Common;
using WebApp.Cloths.Interfaces;
using WebApp.Cloths.Models;
using WebApp.Cloths.Utility;

namespace WebApp.Cloths.Controllers
{
    public class GClothsController : Controller
    {
        private readonly IGCloths _gcloths;
        private readonly ApiUrls _apiUrls;
        public GClothsController(IOptions<ApiUrls> apiUrls, IGCloths gcloths) 
        {
            _apiUrls = apiUrls.Value;
            _gcloths = gcloths;
        }

        public async Task<IActionResult> Index2(int pageId = 1, string filter = "", int take = 2)
        {



            var model = await _gcloths.search(pageId, filter, take,"");
            return View(model);
        }

        public async Task<IActionResult> Index()
        {
            var url = $"{_apiUrls.BaseAddress}{_apiUrls.ClothsAddress}GetAllGrupCloths";
            var token = "";
           
            return View(await _gcloths.GetAll(url, token));
        }

        [HttpGet]
        public IActionResult Create()
        {
            TempData["success"] = null;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(GroupCloths model)
        {
            if (!ModelState.IsValid)
            {
                var url = $"{_apiUrls.BaseAddress}{_apiUrls.ClothsAddress}AddGrupCloths";
                var token = "";
                var res = await _gcloths.Create(url, token, model);

                if (res.Result)
                {
                    TempData["success"] = "true";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["success"] = "false";
                    ModelState.AddModelError("", res.Message);
                    return View(model);
                }

               
            }

            return View(model);
        }

    }
}
