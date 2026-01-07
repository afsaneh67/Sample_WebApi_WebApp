using WebApp.Cloths.Models;

namespace WebApp.Cloths.Interfaces
{
    public interface ICustomer
    {
        public Task<string> GetToken();
        public Task<OperationResult> RegisterNew(register model);
        public Task<LoginResultModel> Login(LoginModel model);
        public Task<string> GetAllGroup();
    }
}
