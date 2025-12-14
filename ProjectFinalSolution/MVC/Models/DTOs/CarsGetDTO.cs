using MVC.Models.Enum;

namespace MVC.Models.DTOs
{
    public class CarsGetDTO
    {
        public int Id { get; set; }
        public string Model { get; set; }


        public string Status { get; set; }
        public string Color { get; set; }

        public string Type { get; set; }
        public PricingPlanDTO PricingPlan { get; set; }
        public List<string> Images { get; set; } = new List<string>();


    }
}
