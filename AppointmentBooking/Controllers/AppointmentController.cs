using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AppointmentBooking.Controllers
{
    public class AppointmentController : BaseController
    {
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Create(
             int customerId,
             int serviceId,
             string appointmentDateTime,
             string notes)
        {
            DateTime date;

            if (!DateTime.TryParse(appointmentDateTime, out date))
            {
                return Json(new { success = false, message = "Invalid date" });
            }

            var result = AppointmentService.CreateAppointment(
                customerId,
                serviceId,
                date,
                notes);

            return Json(new
            {
                success = result.IsSuccess,
                message = result.Message
            });
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult LoadAppointments(
            int? customerId,
            int? serviceId,
            byte? status,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var data = AppointmentService.GetAppointments(
                customerId,
                serviceId,
                status,
                fromDate,
                toDate);

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UpdateStatus(int appointmentId, byte status)
        {
            var result = AppointmentService.UpdateStatus(appointmentId, status);

            return Json(new
            {
                success = result.IsSuccess,
                message = result.Message
            });
        }

        [HttpGet]
        public JsonResult GetAppointmentById(int id)
        {
            var data = AppointmentService.GetAppointmentById(id);

            if (data == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Appointment not found"
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                success = true,
                data
            }, JsonRequestBehavior.AllowGet);
        }
    }



}
