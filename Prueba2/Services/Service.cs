using System.Net.Http.Json;
using Prueba2.Models;

namespace Prueba2.Services
{
    public class Service
    {
        private readonly HttpClient _httpClient;

        public Service(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Driver>> GetDriversAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<F1ApiResponse>("https://f1api.dev/api/drivers");
                return response?.Drivers ?? new List<Driver>();
            }
            catch
            {
                return new List<Driver>();
            }
        }
    }
}
