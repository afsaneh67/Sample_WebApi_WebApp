using WebApi.Cloths.Dtos;
using WebApi.Cloths.Entitie;

namespace WebApi.Cloths.Interface
{
    public interface IUser
    {
        public bool AddUser(UserNew user);
        public bool FindMob(string mobsearch);
        public LoginResultDto LoginUser(LoginModel model);
    }
}
