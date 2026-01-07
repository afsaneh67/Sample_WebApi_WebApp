using WebApi.Cloths.Dtos;
using WebApi.Cloths.Entitie;
using WebApi.Cloths.Paging;

namespace WebApi.Cloths.Interface.Gcloths
{
    public interface IGcloths
    {
        public Task<List<Gcloth>> GetAll();
        public Gcloth GetById(int id);
        public bool AddGroupCloths(GclothsDto model);
        public bool UpdateGroupCloths(int id, GclothsDto model);
        GroupPaging SearchGroupCloths(int pageId, string filter, int take);
    }
}
