using Microsoft.AspNetCore.Mvc;
using MVC.Models.DTOs;
using MVC.Services;

namespace MVC.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ReservationService _reservationService;

        public ReservationController(ReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpGet]
        public IActionResult Index(int carId)
        {
            ViewBag.CarId = carId;
            return View();
        }

        [HttpPost]

        [HttpPost]
        public async Task<IActionResult> Confirm()
        {
            var carId = int.Parse(Request.Form["CarId"]);
            var pickupLocation = Request.Form["PickupLocation"].ToString();
            var pickupStartDate = Request.Form["PickupStartDate"].ToString();
            var pickupStartTime = Request.Form["pickupStartTime"].ToString();
            var dropoffLocation = Request.Form["DropoffLocation"].ToString();
            var pickupEndDate = Request.Form["PickupEndDate"].ToString();
            var pickupEndTime = Request.Form["pickupEndTime"].ToString();

            // Validate
            if (string.IsNullOrEmpty(pickupLocation) ||
                string.IsNullOrEmpty(pickupStartDate) ||
                string.IsNullOrEmpty(pickupStartTime) ||
                string.IsNullOrEmpty(dropoffLocation) ||
                string.IsNullOrEmpty(pickupEndDate) ||
                string.IsNullOrEmpty(pickupEndTime))
            {
                TempData["Error"] = "Please fill all required fields";
                ViewBag.CarId = carId;
                return View("Index");
            }

            try
            {
                var model = new ReservationDto
                {
                    CarId = carId,
                    PickupLocation = pickupLocation,
                    DropoffLocation = dropoffLocation,
                    PickupStartDate = DateOnly.Parse(pickupStartDate),
                    PickupEndDate = DateOnly.Parse(pickupEndDate),
                    pickupStartTime = TimeOnly.Parse(pickupStartTime),
                    pickupEndTime = TimeOnly.Parse(pickupEndTime)
                };

                var reservationId = await _reservationService.CreateReservationAsync(model);

                if (reservationId == null)
                {
                    TempData["Error"] = "Failed to create reservation. Please try again.";
                    ViewBag.CarId = carId;
                    return View("Index");
                }

                TempData["Success"] = "Reservation created successfully!";
                return RedirectToAction("Success", new { id = reservationId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                ViewBag.CarId = carId;
                return View("Index");
            }
        }
        public IActionResult Success(int id)
        {
            ViewBag.ReservationId = id;
            return View();
        }
        public async Task<IActionResult> Payment(int reservationId)
        {
            var reservation = await _reservationService.GetReservationAsync(reservationId);
            return View(reservation);
        }
    }
}
