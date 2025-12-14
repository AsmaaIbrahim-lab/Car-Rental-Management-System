using MVC.Models.Enum;

namespace MVC.Models.DTOs
{
    public class ReservationGetDto
    {
        public int ReservationId { get; set; }

        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerLicenseNumber { get; set; }

        public int CarId { get; set; }
        public string CarModel { get; set; }
        public ReservationStatus ReservationStatus { get; set; }
        public double CarPrice { get; set; }
        public string CarLocationPickup { get; set; }
        public string CarLocationDropoff { get; set; }

        public DateTime PickupDateTime { get; set; }
        public DateTime DropoffDateTime { get; set; }

        public City CustomerCity { get; set; }
    }
}
