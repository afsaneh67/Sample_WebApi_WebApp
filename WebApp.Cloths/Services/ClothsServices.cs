using Microsoft.Extensions.Options;
using WebApp.Cloths.Interfaces;
using WebApp.Cloths.Interfaces.Generic;
using WebApp.Cloths.Models;
using WebApp.Cloths.Services.Generic;
using WebApp.Cloths.Utility;

namespace WebApp.Cloths.Services
{
    public class ClothsServices : RepositoryServices<ClothsModel>, ICloths
    {
        private readonly ApiUrls _apiUrls;
        private readonly IHttpClientFactory _client;
        public ClothsServices(IOptions<ApiUrls> apiUrls, IHttpClientFactory client) : base(client)
        {
            _apiUrls = apiUrls.Value;
            _client = client;
        }

    }
}
