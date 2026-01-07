using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using WebApp.Cloths.Interfaces;
using WebApp.Cloths.Models;
using WebApp.Cloths.Utility;

namespace WebApp.Cloths.ViewComponents.GroupClothsComponent
{
    public class GroupClothsComponent : ViewComponent
    {
        //private readonly IHome _ihome;
        //private readonly ICustomer _customer;
        private readonly IHttpContextAccessor _context;
        private readonly ApiUrls _apiUrls;
        private readonly IHttpClientFactory _client;
        public GroupClothsComponent(IOptions<ApiUrls> apiUrls, IHttpClientFactory client, IHttpContextAccessor context)
        {
            _apiUrls = apiUrls.Value;
            _client = client;
            //public GroupClothsComponent(ICustomer customer,IHome ihome, IHttpContextAccessor context)
            //{
            //    _ihome = ihome;
            _context = context;
            //    _customer = customer;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
           var token = _context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == "JwtSetting").Value;
            var url = $"{_apiUrls.BaseAddress}{_apiUrls.ClothsAddress}GetAllGrupCloths";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var myClient = _client.CreateClient();
            myClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

            HttpResponseMessage response = await myClient.SendAsync(request);
            var res= new List<GroupCloths>();
            if (response.IsSuccessStatusCode)
            {

                var jsonstring = await response.Content.ReadAsStringAsync();
                //List<GroupCloths> res = new List<GroupCloths>();
               res = JsonConvert.DeserializeObject<List<GroupCloths>>(jsonstring);

                //return res;
            }
            else
                res=null;
            return await Task.FromResult((IViewComponentResult)View("GroupClothsComponent",res));

        }

    }
}
