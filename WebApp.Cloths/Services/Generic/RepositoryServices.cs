using Newtonsoft.Json;
using System.Text;
using WebApp.Cloths.Interfaces.Generic;
using WebApp.Cloths.Models;
using WebApp.Cloths.Utility;

namespace WebApp.Cloths.Services.Generic
{
    public class RepositoryServices<T> : IRepository<T> where T : class
    {
        //private readonly ApiUrls _apiUrls;
        private readonly IHttpClientFactory _client;
        public RepositoryServices(IHttpClientFactory client) 
        {
            _client = client;
        }
        public async Task<OperationResult> Create(string url, string token, T model)
        {
           
            var reques = new HttpRequestMessage(HttpMethod.Post, url);
            reques.Content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
            var myclint = _client.CreateClient();

            HttpResponseMessage response = await myclint.SendAsync(reques);

            OperationResult op = new();
            if (response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                op.Result = true;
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

        public Task<bool> Delete(string url, string token, T model)
        {
            throw new NotImplementedException();
        }

        public async Task<List<T>> GetAll(string url, string token)
        {
            //var url = $"{_apiUrls.BaseAddress}{_apiUrls.ClothsAddress}GetAllGrupCloths";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var myClient = _client.CreateClient();
            //myClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

            HttpResponseMessage response = await myClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var jsonstring = await response.Content.ReadAsStringAsync();
                //List<GroupCloths> res = new List<GroupCloths>();
                var res = JsonConvert.DeserializeObject<List<T>>(jsonstring);
                return res;
            }
            else
                return null;
        }

        public Task<T> GetById(string url, string token, int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Update(string url, string token, T model)
        {
            throw new NotImplementedException();
        }
    }
}
