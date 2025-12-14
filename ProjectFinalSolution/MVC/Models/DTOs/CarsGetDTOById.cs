using MVC.Models.Enum;

namespace MVC.Models.DTOs
{
    public class CarsGetDTOById
    {
        public int Id { get; set; }
        public string Model { get; set; }


        public string Status { get; set; }
        public string Describtion { get; set; }

        public string Color { get; set; }

        public string Type { get; set; }
        public PricingPlanDTO PricingPlan { get; set; }

    }
}
