using AppointmentBooking.Models;
using System.Collections.Generic;
using System.Web.Mvc;


namespace AppointmentBooking.Controllers
{
    
    public class ServicesController : Controller
    {
        [HttpGet]
        public JsonResult Index()
        {
            var list = new List<ServiceDto>
        {
            new ServiceDto { ServiceId = 1, Title = "Consultation", DurationMinutes = 30, Price = 150 },
            new ServiceDto { ServiceId = 2, Title = "Follow-up", DurationMinutes = 20, Price = 100 },
            new ServiceDto { ServiceId = 3, Title = "Therapy Session", DurationMinutes = 60, Price = 300 },
            new ServiceDto { ServiceId = 4, Title = "Checkup", DurationMinutes = 15, Price = 80 },
            new ServiceDto { ServiceId = 5, Title = "Premium Consultation", DurationMinutes = 90, Price = 500 }
        };

            return Json(list, JsonRequestBehavior.AllowGet);
        }
    }

}