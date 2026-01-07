
using WebApp.Cloths.Models;

namespace WebApp.Cloths.Interfaces
{
    public interface IHome
    {
        public Task<List<GroupCloths>> GetAllGroupCloths(string token);
    }
}
