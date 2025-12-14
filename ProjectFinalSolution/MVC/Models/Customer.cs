using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class Customer
    {
        [Key]
        public string CustomerId { get; set; }


        public virtual Users User { get; set; }
        public virtual List<Reservation> Reservations { get; set; }
    }
}
