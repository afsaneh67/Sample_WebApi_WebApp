using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using WebApi.Cloths.Context;
using WebApi.Cloths.Dtos;
using WebApi.Cloths.Entitie;
using WebApi.Cloths.Interface;
using WebApi.Cloths.Utility;

namespace WebApi.Cloths.Services
{
    public class UserServices : IUser
    {
        private readonly Dbasecontext _context;
        private readonly JwtSetting _jwtseting;
        private readonly IMapper _mapper;
        public UserServices(Dbasecontext context, IMapper mapper, IOptions<JwtSetting> jwtseting1)
        {
            _context = context;
            _mapper = mapper;
            _jwtseting = jwtseting1.Value;
        }
        public bool AddUser(UserNew user)
        {
            try
            {
                User user1 = new User()
                {
                    Role = user.Role,
                    Email = user.Email,
                    jwtsetting = "",
                    Mob = user.Mob,
                    Password = user.Password,
                    Address = user.Address,
                    Codeposti = user.Codeposti,
                    Plak = int.Parse(user.Plak),

                };
                _context.Users.AddAsync(user1);
                _context.SaveChanges();
                return true;
            }
            catch { return false; }
            
        }

        public bool FindMob(string mobsearch)
        {
           return _context.Users.Any(x => x.Mob == mobsearch);
        }

        public LoginResultDto LoginUser(LoginModel model)
        {

            var customer = _context.Users.SingleOrDefault(c => c.Mob == model.Mob && c.Password == model.Password);
            if (customer == null) return null;

            var key = Encoding.ASCII.GetBytes(_jwtseting.key);

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescription = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name,customer.Id.ToString()),
                    new Claim(ClaimTypes.Role,customer.Role.ToString())
                }),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                    ),
                Issuer = _jwtseting.issuer,
                Audience = _jwtseting.adiunce
            };
            var token = tokenHandler.CreateToken(tokenDescription);
            customer.jwtsetting = tokenHandler.WriteToken(token);
            return _mapper.Map<LoginResultDto>(customer);
        }
    }
}
