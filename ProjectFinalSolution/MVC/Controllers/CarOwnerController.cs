using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class CarOwnerController : Controller
    {
        public IActionResult MyCars()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "CarOwner")
                return RedirectToAction("Index", "Auth");

            return View(); 
        }
    }
}
