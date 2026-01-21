using AppointmentBooking.Common.Result;
using AppointmentBooking.Models;
using System;
using System.Collections.Generic;

namespace AppointmentBooking.Services.Interfaces
{
    public interface IAppointmentService
    {
        OperationResult CreateAppointment(
            int customerId,
            int serviceId,
            DateTime appointmentDateTime,
            string notes);
        
        List<AppointmentListDto> GetAppointments(
            int? customerId,
            int? serviceId,
            byte? status,
            DateTime? fromDate,
            DateTime? toDate);

        AppointmentDetailsDto GetAppointmentById(int appointmentId);

        OperationResult UpdateStatus(int appointmentId, byte status);
    }

}
