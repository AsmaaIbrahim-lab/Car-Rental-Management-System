using MVC.Models.Enum;

namespace MVC.Models.DTOs
{
    public class CarsGetDtoForReservation
    {
        public int Id { get; set; }
        public string Model { get; set; }


        public CarStatus Status { get; set; }

        public string Color { get; set; }

        public string Type { get; set; }
        public CarOneImageDTO CarImages { get; set; }
    }
}
