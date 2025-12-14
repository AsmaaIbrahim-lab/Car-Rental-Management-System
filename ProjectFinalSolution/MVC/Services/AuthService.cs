using System.Net.Http.Json;
using MVC.Models.DTOs;
using System.Text.Json;

namespace MVC.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;

        public AuthService(HttpClient http)
        {
            _http = http;
        }
        
        public async Task<LoginResult?> LoginAsync(LoginModel model)
        {
            try
            {
                var res = await _http.PostAsJsonAsync("api/UserLogin", model);

                if (!res.IsSuccessStatusCode)
                {
                    var error = await res.Content.ReadAsStringAsync();
                    Console.WriteLine($"API Login Failed: {error}");
                    return null;
                }

                var jsonString = await res.Content.ReadAsStringAsync();
                Console.WriteLine($"=== API LOGIN RESPONSE ===");
                Console.WriteLine(jsonString);

                var json = JsonSerializer.Deserialize<JsonElement>(jsonString);

                if (!json.TryGetProperty("role", out var roleProperty))
                {
                    Console.WriteLine("ERROR: 'role' property not found in API response!");
                    Console.WriteLine("Available properties:");
                    foreach (var prop in json.EnumerateObject())
                    {
                        Console.WriteLine($"  - {prop.Name}");
                    }
                    return null;
                }

                return new LoginResult
                {
                    Token = json.GetProperty("token").GetString(),
                    Role = json.GetProperty("role").GetString(),
                    UserId = json.GetProperty("user").GetProperty("id").GetString(),
                    UserName = json.GetProperty("user").GetProperty("userName").GetString()

                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in LoginAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return null;
            }
        }

        public async Task<bool> RegisterAsync(RegisterationModel model)
        {
            var res = await _http.PostAsJsonAsync("api/SignUp", model, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            if (!res.IsSuccessStatusCode)
            {
                var error = await res.Content.ReadAsStringAsync();
                Console.WriteLine($"API Registration Error: {error}");
                return false;
            }

            return true;
        }
    }

    public class LoginResult
    {
        public string Token { get; set; }
        public string Role { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
    }
}
