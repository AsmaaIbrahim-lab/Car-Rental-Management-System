using Microsoft.AspNetCore.Mvc;
using MVC.Models.DTOs;
using MVC.Services;
using System.Net.Http.Headers;
using static System.Net.WebRequestMethods;

namespace MVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _auth;
        private readonly HttpClient _http;

        public AuthController(AuthService auth, HttpClient http)
        {
            _auth = auth;
            _http = http;

        }

        public IActionResult Index() => View();


        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
                return BadRequest(new { message = "Email and Password are required." });

            var result = await _auth.LoginAsync(model);

            if (result == null)
                return BadRequest(new { message = "Invalid credentials" });

            Response.Cookies.Append("jwt", result.Token, new Microsoft.AspNetCore.Http.CookieOptions
            {
                HttpOnly = true,
                Expires = DateTimeOffset.UtcNow.AddHours(1)
            });

            HttpContext.Session.SetString("JWTToken", result.Token);
            HttpContext.Session.SetString("UserRole", result.Role);
            HttpContext.Session.SetString("UserId", result.UserId);
            HttpContext.Session.SetString("UserName", result.UserName);

            Console.WriteLine($"✓ Login successful - Token saved to session");
            Console.WriteLine($"  Role: {result.Role}");
            Console.WriteLine($"  UserId: {result.UserId}");

            return Ok(new
            {
                message = "Login success",
                role = result.Role,
                userId = result.UserId

            });
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterationModel model)
        {
            if (model == null)
                return BadRequest(new { message = "Model is null" });

            Console.WriteLine($"MVC Received: UserName={model.UserName}, Email={model.Email}, Gender={model.Gender}, City={model.City}, Role={model.Role}");

            var success = await _auth.RegisterAsync(model);
            if (!success)
                return BadRequest(new { message = "Registration failed. Check server console for API error details." });

            return Ok(new { message = "Registration success" });
        }
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var token = HttpContext.Session.GetString("JWTToken");

                if (!string.IsNullOrEmpty(token))
                {
                    _http.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);

                    await _http.PostAsync("api/Logout", null);
                }
            }
            catch
            {
            }

            HttpContext.Session.Clear();
            Response.Cookies.Delete("jwt");

            return RedirectToAction("Index", "Auth");
        }

    }
}