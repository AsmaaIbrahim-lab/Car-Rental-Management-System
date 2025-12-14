using MVC.Models.Enum;

namespace MVC.Models
{
    public class Car_CarImage
    {
        public int CarId { get; set; }
        public string ImagePath { get; set; }
        public ImageType ImageType { get; set; }
        public virtual Car Car { get; set; }

    }
}
