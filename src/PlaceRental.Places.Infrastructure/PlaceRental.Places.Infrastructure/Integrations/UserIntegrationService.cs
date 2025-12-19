using Consul;
using System.Net.Http.Json;

namespace PlaceRental.Places.Infrastructure.Integrations
{
    public class UserIntegrationService : IUserIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConsulClient _consulClient;

        public UserIntegrationService(HttpClient httpClient, IConsulClient consulClient)
        {
            _httpClient = httpClient;
            _consulClient = consulClient;
        }

        public async Task<UserIntegrationModel?> GetById(int id)
        {
            var queryResult = await _consulClient.Agent.Services();
            var keyValuePair = queryResult.Response.FirstOrDefault(r => r.Value.Service == "Users");

            var agentService = keyValuePair.Value;
            var serviceUrl = $"{agentService.Address}:{agentService.Port}";

            var fullUrl = $"https://{serviceUrl}/api/users/{id}";

            return await _httpClient.GetFromJsonAsync<UserIntegrationModel>(fullUrl);

            //var result = await response.Content.ReadAsStringAsync();

            //return JsonConvert.DeserializeObject<UserIntegrationModel>(result);

        }
    }
}
