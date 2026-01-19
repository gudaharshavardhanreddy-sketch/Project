using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class DriverController : Controller
    {
        public IActionResult driver_dashboard() // Matches driver_dashboard.cshtml
        {
            return View();
        }

        public IActionResult driver_current_trip()
        {
            return View();
        }
    }
}
