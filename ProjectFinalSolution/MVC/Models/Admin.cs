using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class Admin
    {
        [Key]
        public string AdminId { get; set; }

        public virtual Users User { get; set; }
        public virtual List<Car> Cars { get; set; }
        public virtual List<Reservation> Reservations { get; set; }

    }
}
