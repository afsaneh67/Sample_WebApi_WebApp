using WebApp.Cloths.Models;

namespace WebApp.Cloths.Interfaces.Generic
{
    public interface IRepository <T> where T:class
    {
        Task<List<T>> GetAll(string url, string token);
        Task<T> GetById(string url, string token,int id);
        Task<OperationResult> Create(string url, string token,T model);
        Task<bool> Update(string url, string token, T model);
        Task<bool> Delete(string url, string token, T model);
    }
}
