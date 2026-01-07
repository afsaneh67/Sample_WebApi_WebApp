using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using WebApp.Cloths.Interfaces;
using WebApp.Cloths.Models;
using WebApp.Cloths.Utility;

namespace WebApp.Cloths.Services
{
    public class CustomerServices: ICustomer
    {
        private readonly ApiUrls _apiUrls;
        private readonly IHttpClientFactory _client;

        public CustomerServices(IOptions<ApiUrls> apiUrls, IHttpClientFactory client)
        {
            _apiUrls = apiUrls.Value;
            _client = client;

        }

        public async Task<string> GetAllGroup()
        {
            var url = $"{_apiUrls.BaseAddress}{_apiUrls.ClothsAddress}GetAllGrupCloths";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var myClient = _client.CreateClient();
            //myClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

            HttpResponseMessage response = await myClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                //var res = JsonConvert.DeserializeObject<List<GroupCloths>>(json);
                return json;

             //   var jsonstring = await response.Content.ReadAsStringAsync();
             //   //List<GroupCloths> res = new List<GroupCloths>();
             //var    res = JsonConvert.DeserializeObject<List<GroupCloths>>(jsonstring);
                
             //   return res;
            }
            else
                return null;
        }

        public async Task<string> GetToken()
        {
            var url = $"{_apiUrls.BaseAddress}{_apiUrls.CustomrAddress}create";
            var reques = new HttpRequestMessage(HttpMethod.Get, url) ; 
            var myclint = _client.CreateClient();

            HttpResponseMessage response =await  myclint.SendAsync(reques);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var jsonstring = await response.Content.ReadAsStringAsync();
                return jsonstring.ToString();
            }

            else
                return null;


        }

        public async Task<LoginResultModel> Login(LoginModel model)
        {

            var url = $"{_apiUrls.BaseAddress}{_apiUrls.CustomrAddress}Login";
            var reques = new HttpRequestMessage(HttpMethod.Post, url);
            reques.Content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
            var myclint = _client.CreateClient();

            HttpResponseMessage response = await myclint.SendAsync(reques);

            OperationResult op = new();

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var res = JsonConvert.DeserializeObject<LoginResultModel>(jsonString);
                return res;
            }
          

            else
            {
                return null;
            }


            
        }

        public async Task<OperationResult> RegisterNew(register model)
        {

            var url = $"{_apiUrls.BaseAddress}{_apiUrls.CustomrAddress}Register";
            var reques = new HttpRequestMessage(HttpMethod.Post, url);
            reques.Content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
            var myclint = _client.CreateClient();

            HttpResponseMessage response = await myclint.SendAsync(reques);

            OperationResult op = new();
            if (response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                op.Result=true;
                op.Message = "";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var res = JsonConvert.DeserializeObject<ErrorMessage>(jsonString);
                op.Result = false;
                op.Message = res.error;
            }

            else
            {
                op.Result = false;
                op.Message = "خطای سمت سرور .....";
            }


            return op;
        }
    }
}
