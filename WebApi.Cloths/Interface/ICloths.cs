using WebApi.Cloths.Entitie;
using WebApi.Cloths.Paging;

namespace WebApi.Cloths.Interface
{
    public interface ICloths
    {
        Task<List<Cloth>> GetAll(int id);
        public Task<Cloth> GetByIdCloths(int id);
        public bool AddCloth(Cloth model);
        public bool UpadeCloth(int id, Cloth model);
        public bool DeleteCloth(int id);
        public string gettoken();

       
    }
}
