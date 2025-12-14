namespace MVC.Models.DTOs
{
    public class ReservationDto
    {
        public DateOnly PickupStartDate { get; set; }

        public DateOnly PickupEndDate { get; set; }
        public TimeOnly pickupStartTime { get; set; }
        public TimeOnly pickupEndTime { get; set; }
        public int CarId { get; set; }
        public string PickupLocation { get; set; }
        public string DropoffLocation { get; set; }
    }
}
