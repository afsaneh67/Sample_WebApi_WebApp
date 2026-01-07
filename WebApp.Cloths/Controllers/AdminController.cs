using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using WebApp.Cloths.Interfaces;
using WebApp.Cloths.Interfaces.Generic;
using WebApp.Cloths.Models;
using WebApp.Cloths.Utility;

namespace WebApp.Cloths.Controllers
{
    public class AdminController : Controller
    {
        private readonly ICloths _cloths;
        private readonly IGCloths _gcloths;
        private readonly ApiUrls _apiUrls;
        public AdminController(IOptions<ApiUrls> apiUrls, ICloths cloths, IGCloths gcloths)
        {
            _apiUrls = apiUrls.Value;
            _cloths = cloths;
            _gcloths = gcloths;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[HttpGet]
        public async Task<IActionResult> Create()
        {
          
            var url = $"{_apiUrls.BaseAddress}{_apiUrls.ClothsAddress}GetAllGrupCloths";
            var token = "";
            ViewBag.GroupId = new SelectList(await _gcloths.GetAll(url,token), "Id", "Title");
            //TempData["success"] = null;
            ViewBag.IsSuccess = false;
            ViewBag.IsError = false;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ClothsModel model)
        {
            //, IFormFile picture
            var url = $"{_apiUrls.BaseAddress}{_apiUrls.ClothsAddress}AddCloths";
            var token = "";


            //if (picture == null || !picture.IsImage())
            //{
            //    ModelState.AddModelError("Image", "لطفا عکس با فرمت jpg واردکنید .");
            //    return View(vila);
            //}

            ////convert picture to byte[]

            //using (var open = picture.OpenReadStream())
            //using (var ms = new MemoryStream())
            //{
            //    open.CopyTo(ms);
            //    vila.Image = ms.ToArray();
            //}


            ////edit
            //if (picture != null)
            //{
            //    if (!picture.IsImage())
            //    {
            //        ModelState.AddModelError("Image", "لطفا عکس با فرمت jpg واردکنید .");
            //        return View(vila);
            //    }
            //    using (var open = picture.OpenReadStream())
            //    using (var ms = new MemoryStream())
            //    {
            //        open.CopyTo(ms);
            //        vila.Image = ms.ToArray();
            //    }
            //}


            //if (model.darsathafif != null)
            //{
            //    string strExt = Path.GetExtension(model.darsathafif.FileName);

            //    if (strExt != ".jpg")
            //    {
            //        return false;
            //    }

            //    string filePath = "";

            //    //model.ImgName =strExt;
            //    filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/driver/", model.strExt);

            //    using (var stream = new FileStream(filePath, FileMode.Create))
            //    {
            //        model.darsathafif.CopyTo(stream);
            //    }


            //    return true;
            //}


            if (ModelState.IsValid)
            {
               
                var res = await _cloths.Create(url, token, model);

                if (res.Result)
                {
                    ViewBag.IsSuccess = true;
                    //TempData["success"] = "true";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ViewBag.IsSuccess = false;
                    ViewBag.IsError = false;
                    //TempData["success"] = "false";
                    //ModelState.AddModelError("", res.Message);
                    //ViewBag.GroupId = new SelectList(await _gcloths.GetAll(url, token), "Id", "Title",model.id_group);
                    return View(model);
                }
            }
            else
            {
                ViewBag.IsSuccess = false;
                ViewBag.IsError = false;
            }
            ////ViewBag.GroupId = new SelectList(await _gcloths.GetAll(url, token), "Id", "Title", model.id_group);
            return View(model);
        }
    }
}
