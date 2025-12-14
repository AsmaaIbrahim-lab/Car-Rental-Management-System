using MVC.Models.DTOs;
using System.Text.Json;

namespace MVC.Services
{
    public class CarsService
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public CarsService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("http://localhost:5059/");
        }

        public async Task<List<CarsGetDTO>> GetAllCarsAsync()
        {
            var resp = await _http.GetAsync("api/Cars/Get");
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CarsGetDTO>>(json, JsonOptions) ?? new List<CarsGetDTO>();
        }

        public async Task<CarsGetDTOById?> GetCarByIdAsync(int id)
        {
            var resp = await _http.GetAsync($"api/Cars/Get/{id}");  
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<CarsGetDTOById>(json, JsonOptions);
        }

        public async Task<CarImageDTO?> GetCarImagesAsync(int id)
        {
            var resp = await _http.GetAsync($"api/Cars/GetImages/{id}");
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<CarImageDTO>(json, JsonOptions);
        }

        public async Task<CarOneImageDTO?> GetOneCarImageAsync(int id)
        {
            var resp = await _http.GetAsync($"api/Cars/GetOneImage/{id}");
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<CarOneImageDTO>(json, JsonOptions);
        }

        public async Task<List<CarsGetDTO>> FilterByAvailabilityAsync(string status)
        {
            var resp = await _http.GetAsync($"api/Cars/FilterByAvailability?status={Uri.EscapeDataString(status)}");
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CarsGetDTO>>(json, JsonOptions) ?? new List<CarsGetDTO>();
        }

        public async Task<List<CarsGetDTO>> FilterByColorAsync(string color)
        {
            var resp = await _http.GetAsync($"api/Cars/FilterByColor?color={Uri.EscapeDataString(color)}");
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CarsGetDTO>>(json, JsonOptions) ?? new List<CarsGetDTO>();
        }

        public async Task<List<CarsGetDTO>> FilterByTypeAsync(string type)
        {
            var resp = await _http.GetAsync($"api/Cars/FilterByType?type={Uri.EscapeDataString(type)}");
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CarsGetDTO>>(json, JsonOptions) ?? new List<CarsGetDTO>();
        }

        public async Task<List<CarsGetDTO>> FilterByPriceAsync(double price)
        {
            var resp = await _http.GetAsync($"api/Cars/FilterByPrice?price={price}");
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CarsGetDTO>>(json, JsonOptions) ?? new List<CarsGetDTO>();
        }

        public async Task<List<CarsGetDTO>> FilterByPlanTypeAsync(string planType)
        {
            var resp = await _http.GetAsync($"api/Cars/FilterByPlan_type?plan_type={Uri.EscapeDataString(planType)}");
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CarsGetDTO>>(json, JsonOptions) ?? new List<CarsGetDTO>();
        }
    }
}