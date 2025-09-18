using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherApp.Models;
using WeatherAppMvc.Models;

namespace WeatherAppMvc.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private readonly string _apiKey = "3d1f0f7c35af7ceab6838bba37b8168c"; // Sett inn nøkkelen her

        public async Task<WeatherResponse?> GetWeatherAsync(string city)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric&lang=no";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<WeatherResponse>(json);
        }
    }
}
