using WebApp.Cloths.Interfaces.Generic;
using WebApp.Cloths.Models;
using WebApp.Cloths.Services.Generic;

namespace WebApp.Cloths.Interfaces
{
    public interface IGCloths: IRepository<GroupCloths>
    {
        Task<GroupPaging> search(int pageId, string filter, int take, string token);
    }
}
