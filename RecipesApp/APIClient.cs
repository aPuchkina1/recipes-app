using Newtonsoft.Json;
using RecipesContracts.ViewModels;
using System.Net.Http.Headers;
using System.Text;

namespace RecipesWebApp
{
    public static class APIClient
    {
        private static HttpClient _client = CreateDefaultClient();

        public static AppUserViewModel? User { get; set; }

        private static HttpClient CreateDefaultClient()
        {
            return new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7057/")
            };
        }

        internal static void ReplaceForTests(HttpClient client)
        {
            _client = client;
        }


        public static T? GetRequest<T>(string request)
        {
            var response = _client.GetAsync(request).Result;
            response.EnsureSuccessStatusCode();
            var result = response.Content.ReadFromJsonAsync<T>().Result;
            return result;
        }

        public static void PostRequest(string request, object model)
        {
            string json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = _client.PostAsync(request, content).Result;
            response.EnsureSuccessStatusCode();
        }

        public static TResponse? PostRequest<TRequest, TResponse>(string request, TRequest model)
        {
            string json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = _client.PostAsync(request, content).Result;
            response.EnsureSuccessStatusCode();

            TResponse? result = response.Content.ReadFromJsonAsync<TResponse>().Result;
            return result;
        }
    }
}
