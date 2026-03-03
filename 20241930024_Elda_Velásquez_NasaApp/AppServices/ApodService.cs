using System.Text.Json;
using _20241930024_Elda_Velásquez_NasaApp.Modelos;

namespace _20241930024_Elda_Velásquez_NasaApp.AppServices
{
    public class ApodService
    {
        private const string API_KEY = "DEMO_KEY";
        private const string BASE_URL = "https://api.nasa.gov/planetary/apod";
        private readonly HttpClient _httpClient;

        public ApodService()
        {
            _httpClient = new HttpClient();
        }

        // Obtener listado de las fotos
        public async Task<List<Apod>> ObtenerFotos()
        {
            string url = $"{BASE_URL}?api_key={API_KEY}&count=10";

            HttpResponseMessage response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            List<Apod>? fotos = JsonSerializer.Deserialize<List<Apod>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return fotos ?? new List<Apod>();
        }
    }
}