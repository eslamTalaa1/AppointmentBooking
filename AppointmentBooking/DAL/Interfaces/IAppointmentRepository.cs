using AppointmentBooking.Models;
using System;
using System.Collections.Generic;

namespace AppointmentBooking.DAL.Interfaces
{
    public interface IAppointmentRepository
    {
        void CreateAppointment(int customerId, int serviceId, DateTime dateTime, string notes);


        List<AppointmentListDto> GetAppointments(
            int? customerId,
            int? serviceId,
            byte? status,
            DateTime? fromDate,
            DateTime? toDate);

        AppointmentDetailsDto GetAppointmentById(int appointmentId);

        void UpdateStatus(int appointmentId, byte status);
    }
}

