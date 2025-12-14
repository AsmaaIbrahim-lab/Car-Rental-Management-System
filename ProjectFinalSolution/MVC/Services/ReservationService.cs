using MVC.Models.DTOs;
using System.Net.Http.Json;

namespace MVC.Services
{
    public class ReservationService
    {
        private readonly HttpClient _http;

        public ReservationService(HttpClient http)
        {
            _http = http;
        }

        public async Task<int?> CreateReservationAsync(ReservationDto reservation)
        {
            try
            {
                Console.WriteLine("=== CALLING API ===");
                Console.WriteLine($"URL: {_http.BaseAddress}api/Reservation/create");
                Console.WriteLine($"CarId: {reservation.CarId}");
                Console.WriteLine($"PickupDate: {reservation.PickupStartDate}");
                Console.WriteLine($"PickupTime: {reservation.pickupStartTime}");

                var response = await _http.PostAsJsonAsync("api/Reservation/create", reservation);

                Console.WriteLine($"Status Code: {response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"ERROR: {errorContent}");
                    return null;
                }

                var reservationId = await response.Content.ReadFromJsonAsync<int>();
                return reservationId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EXCEPTION: {ex.Message}");
                return null;
            }
        }

        public async Task<ReservationGetDto?> GetReservationAsync(int id)
        {
            return await _http.GetFromJsonAsync<ReservationGetDto>(
                $"api/Reservation/GetReservation/{id}");
        }
    }
}