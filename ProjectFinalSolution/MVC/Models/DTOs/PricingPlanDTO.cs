using MVC.Models.Enum;

namespace MVC.Models.DTOs
{
    public class PricingPlanDTO
    {
        public string Plan_type { get; set; }
        public double PricePerUnit { get; set; }
    }
}
