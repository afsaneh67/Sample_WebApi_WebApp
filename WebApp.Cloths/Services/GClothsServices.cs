using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using WebApp.Cloths.Interfaces;
using WebApp.Cloths.Interfaces.Generic;
using WebApp.Cloths.Models;
using WebApp.Cloths.Services.Generic;
using WebApp.Cloths.Utility;

namespace WebApp.Cloths.Services
{
    public class GClothsServices:  RepositoryServices<GroupCloths>, IGCloths
    {
        private readonly ApiUrls _apiUrls;
        private readonly IHttpClientFactory _client;
        public GClothsServices(IOptions<ApiUrls> apiUrls, IHttpClientFactory client) :base(client)
        {
            _apiUrls = apiUrls.Value;
            _client = client;
        }


        public async Task<GroupPaging> search(int pageId, string filter, int take, string token)
        {
            var url = $"{_apiUrls.BaseAddress}{_apiUrls.ClothsAddress}Search?pageId={pageId}&filter={filter}&take={take}";

            var request = new HttpRequestMessage(HttpMethod.Get, url);

            var myClient = _client.CreateClient();

            //myClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

          //  myClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");


            // send version api
            //myClient.DefaultRequestHeaders.Add("X-ApiVersion", "2");


            HttpResponseMessage responseMessage = await myClient.SendAsync(request);



            if (responseMessage.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var jsonString = await responseMessage.Content.ReadAsStringAsync();
                var paging = JsonConvert.DeserializeObject<GroupPaging>(jsonString);
                return paging;
            }
            return null;
        }
    }
}
