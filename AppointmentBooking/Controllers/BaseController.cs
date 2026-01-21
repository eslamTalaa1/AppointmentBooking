using AppointmentBooking.DAL.Repositories;
using AppointmentBooking.Services.Implementations;
using AppointmentBooking.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AppointmentBooking.Controllers
{
    public class BaseController : Controller
    {
        protected IAppointmentService AppointmentService =>
     new AppointmentService(new AppointmentRepository());
    }
}