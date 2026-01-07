using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using NuGet.Common;
using WebApp.Cloths.Interfaces;
using WebApp.Cloths.Models;
using WebApp.Cloths.Utility;

namespace WebApp.Cloths.Services
{
    public class HomeServices : IHome
    {
        private readonly ApiUrls _apiUrls;
        private readonly IHttpClientFactory _client;

        public HomeServices(IOptions<ApiUrls> apiUrls, IHttpClientFactory client)
        {
            _apiUrls = apiUrls.Value;
            _client = client;

        }
        public async Task<List<GroupCloths>> GetAllGroupCloths(string token)
        {

            var url = $"{_apiUrls.BaseAddress}{_apiUrls.ClothsAddress}GetAllGrupCloths";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var myClient = _client.CreateClient();
           
            myClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

            HttpResponseMessage response = await myClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {

                var jsonstring = await response.Content.ReadAsStringAsync();
                var res = (JsonConvert.DeserializeObject<List<GroupCloths>>(jsonstring));
                return res;
            }
            else
                return null;
        }
    }
}
