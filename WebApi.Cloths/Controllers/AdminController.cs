using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.Cloths.Dtos;
using WebApi.Cloths.Entitie;
using WebApi.Cloths.Interface.Gcloths;
using WebApi.Cloths.Interface;
using WebApi.Cloths.Paging;

namespace WebApi.Cloths.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    [ApiController]
    [ApiVersion("1.0")]
    public class AdminController : ControllerBase
    {
        private readonly IGcloths _igcloths;
        private readonly ICloths _icloths;
        private readonly IMapper _mapper;

        public AdminController(IGcloths igcloths, IMapper mapper, ICloths icloths)
        {
            _igcloths = igcloths;
            _mapper = mapper;
            _icloths = icloths;
        }
        //#region IGcloths
        //[Authorize]
        [HttpGet(Name = "GetAllGrupCloths")]
        //[ProducesResponseType(typeof(List<GclothsDto>), StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<GclothsDto>))]
        public async Task<IActionResult> GetAllGrupCloths()
        {
            List<Gcloth> model =await _igcloths.GetAll();
            if (model == null) return NotFound();
            List<GclothsDto> vv = new List<GclothsDto>();
            foreach (var x in model)
            {
                vv.Add(_mapper.Map<GclothsDto>(x));
            }
            return Ok(vv);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}", Name = "GetByIdGrupCloths")]

        //[ProducesResponseType(typeof(GclothsDto), StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetByIdGrupCloths(int id)
        {
            var model = _igcloths.GetById(id);
            if (model == null) return NotFound();
            var vv = new GclothsDto();
            vv = _mapper.Map<GclothsDto>(model);


            return Ok(vv);
        }
        [HttpPost(Name = "AddGrupCloths")]
        //[ProducesResponseType(typeof(List<GclothsDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]

        public IActionResult AddGrupCloths(GclothsDto model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "خطای سیستمی ... لطفا مجددا اقدام نمایید !!!");
                return StatusCode(500, ModelState);
            }
            else if (_igcloths.AddGroupCloths(model))
            {
                return StatusCode(StatusCodes.Status201Created);

            }
            else {
                return BadRequest(ModelState);
            }

            //if (_igcloths.AddGroupCloths(model)) return RedirectToAction("GetAllGrupCloths");
            //ModelState.AddModelError("Error", "خطا در سرور");
            //return BadRequest(ModelState);
        }


        [HttpPatch("{id:int}", Name = "UpdateGrupCloths")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateGrupCloths(int id, GclothsDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (_igcloths.UpdateGroupCloths(id, model)) return Ok(StatusCodes.Status200OK);
            ModelState.AddModelError("Error", "خطا در سرور");
            return BadRequest(ModelState);
        }
        //#endregion

        //#region 
        [HttpPost(Name = "AddCloths")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult AddCloths(ClothsDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (_icloths.AddCloth(_mapper.Map<Cloth>(model))) return Ok(StatusCodes.Status200OK);
            ModelState.AddModelError("Error", "خطای سرور");
            return BadRequest(ModelState);
        }

        [HttpGet("{id:int}", Name = "AllClothsByIdgroup")]
        public async Task<IActionResult> AllClothsByIdgroup(int id)
        {
            var m = await _icloths.GetAll(id);
            var model = new List<ClothsDto>();

            m.ForEach(x =>
            {
                model.Add(_mapper.Map<ClothsDto>(x));
            });
            return Ok(model);
        }


        [HttpGet("{id:int}", Name = "AllClothsByIdCloths")]
        public async Task<IActionResult> AllClothsByIdCloths(int id)
        {
            var m = await _icloths.GetByIdCloths(id);
            var model = _mapper.Map<ClothsDto>(m);
            return Ok(model);
        }
        //#endregion


        /// <summary>
        /// جست وجوی ویلا
        /// </summary>
        /// <param name="pageId">صفحه چندم ؟</param>
        /// <param name="filter">متن جست وجو</param>
        /// <param name="take">تعداد نمایش</param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(GroupPaging))]
        [ProducesResponseType(400)]
        public IActionResult Search(int pageId = 1, string? filter = "", int take = 2)
        {
            if (pageId < 1 || take < 1) return BadRequest();
            var model = _igcloths.SearchGroupCloths(pageId, filter, take);
            return Ok(model);
        }
    }
}
