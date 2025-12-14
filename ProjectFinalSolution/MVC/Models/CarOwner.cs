using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class CarOwner
    {
        [Key]
        public string CarOwnerId { get; set; }

        public virtual Users User { get; set; }
        public virtual ICollection<Car> Cars { get; set; }

    }
}
