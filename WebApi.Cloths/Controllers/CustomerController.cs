using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using WebApi.Cloths.Dtos;
using WebApi.Cloths.Entitie;
using WebApi.Cloths.Interface;
using WebApi.Cloths.Utility;

namespace WebApi.Cloths.Controllers
{


    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    [ApiController]
    [ApiVersion("1.0")]
    public class CustomerController : ControllerBase
    {
        private readonly JwtSetting _jwtseting;
        private readonly ICloths _icloths;
        private readonly IUser _iuser;
        public CustomerController(IOptions<JwtSetting> jwtSetting, ICloths icloths, IUser iuser)
        {
            _jwtseting = jwtSetting.Value;
            _icloths = icloths;
            _iuser= iuser;
        }
        [HttpPost(Name = "Register")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]
        public IActionResult Register(UserNew model)
        { 
            if (ModelState.IsValid)
            {
                if (_iuser.FindMob(model.Mob))
                {
                    return BadRequest(new { error = "شماره موبایل تکراری است ." });

                    //ModelState.AddModelError(nameof(model.Mob), "موبایل تکراری است");
                    //return StatusCode(StatusCodes.Status400BadRequest, ModelState);
                }
                else if (_iuser.AddUser(model))
                {
                   return StatusCode(StatusCodes.Status201Created);
                 
                }
                else
                {   
                   ModelState.AddModelError("", "خطای سیستمی ... لطفا مجددا اقدام نمایید !!!");
                   return StatusCode(500, ModelState);
                   
                }
            }
            else
            {
                return BadRequest(ModelState);

            }
        }
        /// <summary>
        /// 
        /// ایا شماره موبایل دارد یا نه
        /// </summary>
        /// <param name="mob"></param>
        /// <returns></returns>
        [HttpGet(Name = "Findmob")]
        public IActionResult Findmob(string mob)
        { 
            return Ok(_iuser.FindMob(mob));

        }

            /// <summary>
            /// ورود کاربر
            /// </summary>
            /// <returns></returns>

            [HttpPost(Name = "Login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            return Ok(_iuser.LoginUser(model));
            //var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_jwtseting.key));
            //var sin = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);
            //var claim1 = new List<Claim>
            //{
            //        new Claim(ClaimTypes.Name,"afsoon"),
            //        new Claim(ClaimTypes.Role,"Admin")
            //    //new Claim("firstname","afsoon"),
            //    //new Claim("lastname","rabie")
            //};


            //var claims2 = new[]
            //{
            //   new Claim("firstname","afsoon"),
            //   new Claim("lastname","rabie")
            //};


            //var jwthandler = new JwtSecurityTokenHandler();
            //var des1 = new SecurityTokenDescriptor
            //{
            //    Audience = _jwtseting.adiunce,
            //    Issuer = _jwtseting.issuer,
            //    SigningCredentials = sin,
            //    Expires = DateTime.Now.AddMinutes(30),
            //    Subject = new ClaimsIdentity(claims2),

            //};
            //var token1 = jwthandler.CreateToken(des1);
            //return Ok(jwthandler.WriteToken(token1));


            //var des = new JwtSecurityToken(
            //    audience: _jwtseting.adiunce,
            //    issuer: _jwtseting.issuer,
            //    signingCredentials: sin,
            //    expires: DateTime.Now.AddMinutes(30),
            //    claims: claim1

            //    );
            //var token = jwthandler.WriteToken(des);
            //return Ok(token);




        }
    }
}
