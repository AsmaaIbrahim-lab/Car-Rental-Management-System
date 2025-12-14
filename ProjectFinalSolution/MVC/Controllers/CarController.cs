using Microsoft.AspNetCore.Mvc;
using MVC.Models.DTOs;
using MVC.Services;
using System.Net.Http;
using System.Net.Http.Headers;

namespace MVC.Controllers
{
    public class CarController : Controller
    {
        private readonly CarsService _carService;
        private readonly ILogger<CarController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public CarController(CarsService carService, ILogger<CarController> logger, IHttpClientFactory httpClientFactory)
        {
            _carService = carService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetCars(string? status, string? color, string? type, double? price, string? plan_type, string? sort)
        {
            try
            {
                _logger.LogInformation("GetCars called");

                List<CarsGetDTO> result;

                if (!string.IsNullOrWhiteSpace(status))
                    result = await _carService.FilterByAvailabilityAsync(status);
                else if (!string.IsNullOrWhiteSpace(color))
                    result = await _carService.FilterByColorAsync(color);
                else if (!string.IsNullOrWhiteSpace(type))
                    result = await _carService.FilterByTypeAsync(type);
                else if (price.HasValue)
                    result = await _carService.FilterByPriceAsync(price.Value);
                else if (!string.IsNullOrWhiteSpace(plan_type))
                    result = await _carService.FilterByPlanTypeAsync(plan_type);
                else
                    result = await _carService.GetAllCarsAsync();

                _logger.LogInformation($"Got {result.Count} cars");

                if (!string.IsNullOrEmpty(sort))
                {
                    result = sort switch
                    {
                        "priceLowHigh" => result.OrderBy(r => r.PricingPlan?.PricePerUnit ?? double.MaxValue).ToList(),
                        "priceHighLow" => result.OrderByDescending(r => r.PricingPlan?.PricePerUnit ?? 0).ToList(),
                        _ => result
                    };
                }

                return Json(result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error calling API");
                return StatusCode(500, new { error = "API connection failed", message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCars");
                return StatusCode(500, new { error = "Failed to fetch cars", message = ex.Message, stackTrace = ex.StackTrace });
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null) return NotFound();

            return View(car);
        }

        [HttpGet]
        public async Task<IActionResult> GetCarJson(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            return Json(car);
        }


        [HttpGet]
        public async Task<IActionResult> Images(int id)
        {
            var images = await _carService.GetCarImagesAsync(id);
            if (images == null) return NotFound();
            return Json(images);
        }
        [HttpPost]
        public async Task<IActionResult> Create()
        {
            var token = Request.Cookies["jwt"];
            if (string.IsNullOrEmpty(token))
                return Unauthorized();

            var httpClient = _httpClientFactory.CreateClient();
            httpClient.BaseAddress = new Uri("http://localhost:5059/");
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            try
            {
                using var formData = new MultipartFormDataContent();

                formData.Add(new StringContent(Request.Form["Model"]), "Model");
                formData.Add(new StringContent(Request.Form["Number"]), "Number");
                formData.Add(new StringContent(Request.Form["Color"]), "Color");
                formData.Add(new StringContent(Request.Form["Type"]), "Type");
                formData.Add(new StringContent(Request.Form["Status"]), "Status");
                formData.Add(new StringContent(Request.Form["Location"]), "Location");
                formData.Add(new StringContent(Request.Form["ImageType"]), "ImageType");
                formData.Add(new StringContent(Request.Form["Describtion"]), "Describtion");
              ;

                if (!string.IsNullOrEmpty(Request.Form["PlanId"]))
                    formData.Add(new StringContent(Request.Form["PlanId"]), "PlanId");

                var files = Request.Form.Files;
                foreach (var file in files)
                {
                    var fileContent = new StreamContent(file.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                    formData.Add(fileContent, "Images", file.FileName);
                }

                var response = await httpClient.PostAsync("api/Cars/create", formData);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Failed to create car: {error}");
                    return BadRequest(error);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating car");
                return StatusCode(500, ex.Message);
            }
        }
    }
}