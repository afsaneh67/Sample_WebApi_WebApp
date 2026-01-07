using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApi.Cloths.Context;
using WebApi.Cloths.Entitie;
using WebApi.Cloths.Interface;
using WebApi.Cloths.Utility;

namespace WebApi.Cloths.Services
{
    public class ClothServices : ICloths
    {
        private Dbasecontext _context;
        private readonly JwtSetting _setting;
        public ClothServices(Dbasecontext context, IOptions<JwtSetting> setting)
        {
            _context = context;
            _setting = setting.Value;
        }
        public bool AddCloth(Cloth model)
        {
            _context.Cloths.Add(model);
            _context.SaveChanges();
            return true;
        }

        public bool DeleteCloth(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Cloth>> GetAll(int id)
        {
            return await _context.Cloths.Where(c => c.id_group == id).ToListAsync();
        }

        public async Task<Cloth> GetByIdCloths(int id)
        {
            return await _context.Cloths.FirstOrDefaultAsync(c => c.id == id);
        }

        public string gettoken()
        {

            var key = Encoding.ASCII.GetBytes(_setting.key);

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescription = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name,"afsaneh"),
                    new Claim(ClaimTypes.Role,"admin")
                }),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                    ),
                Issuer = _setting.issuer,
                Audience = _setting.adiunce
            };
            var token = tokenHandler.CreateToken(tokenDescription);
            return tokenHandler.WriteToken(token);
        }

        public bool UpadeCloth(int id, Cloth model)
        {
            var model1 = _context.Cloths.FirstOrDefault(c => c.id == id);
            model1.Code = model.Code;
            model1.darsathafif = model.darsathafif;
            model1.id_group = model.id_group;
            model1.jen = model.jen;
            model1.Name = model.Name;
            model1.Number = model.Number;
            model1.price = model.price;
            model1.Pricetak = model.Pricetak;
            model1.Tozih = model.Tozih;
            _context.Cloths.Update(model1);
            _context.SaveChanges();
            return true;
        }
    }
}
