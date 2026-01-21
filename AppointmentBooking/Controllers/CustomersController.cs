using AppointmentBooking.DAL.Repositories;
using AppointmentBooking.Models;
using AppointmentBooking.Services.Implementations;
using AppointmentBooking.Services.Interfaces;
using System.Collections.Generic;
using System.Web.Mvc;

namespace AppointmentBooking.Controllers
{

    public class CustomersController : Controller
    {
        private readonly ICustomerService _service =
        new CustomerService(new CustomerRepository());

        [HttpGet]
        public JsonResult Index()
        {
            var data = _service.GetActiveCustomers();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

    }

}