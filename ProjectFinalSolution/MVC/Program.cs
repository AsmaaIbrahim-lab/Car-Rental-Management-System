using MVC.Services;
using System.Text.Json;

namespace MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add MVC
            builder.Services.AddControllersWithViews()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                });

            // ? ADD THIS LINE - Required for AuthTokenHandler
            builder.Services.AddHttpContextAccessor();

            // Session Support (for Auth)
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(2);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddTransient<AuthTokenHandler>();

            builder.Services.AddHttpClient<AuthService>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5059/");
            });

            // Car Service
            builder.Services.AddHttpClient<CarsService>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5059/");
            })
            .AddHttpMessageHandler<AuthTokenHandler>(); 

            builder.Services.AddHttpClient<ReservationService>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5059/");
            })
            .AddHttpMessageHandler<AuthTokenHandler>(); // ? Add token handler

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseSession();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Index}/{id?}");

            app.Run();
        }
    }
}