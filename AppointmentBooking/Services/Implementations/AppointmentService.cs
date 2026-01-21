using AppointmentBooking.Common.Enums;
using AppointmentBooking.Common.Result;
using AppointmentBooking.DAL.Interfaces;
using AppointmentBooking.Models;
using AppointmentBooking.Services.Interfaces;
using System;
using System.Collections.Generic;

namespace AppointmentBooking.Services.Implementations
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;
        public AppointmentService(IAppointmentRepository repository)
        {
            _repository = repository;
        }
        
        public OperationResult CreateAppointment(
            int customerId,
            int serviceId,
            DateTime appointmentDateTime,
            string notes)
        {
            try
            {
                if (customerId <= 0 || serviceId <= 0)
                    return OperationResult.Failure("Invalid customer or service.");

                if (appointmentDateTime <= DateTime.Now)
                    return OperationResult.Failure("Appointment date must be in the future.");

                _repository.CreateAppointment(
                    customerId,
                    serviceId,
                    appointmentDateTime,
                    notes);

                return OperationResult.Success("Appointment created successfully.");
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                return OperationResult.Failure(
                    "Something went wrong while creating appointment.");
            }
        }
        public List<AppointmentListDto> GetAppointments(
            int? customerId,
            int? serviceId,
            byte? status,
            DateTime? fromDate,
            DateTime? toDate)
        {
            try
            {
                return _repository.GetAppointments(
                    customerId,
                    serviceId,
                    status,
                    fromDate,
                    toDate);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                return new List<AppointmentListDto>();
            }
        }
        public AppointmentDetailsDto GetAppointmentById(int appointmentId)
        {
            try
            {
                if (appointmentId <= 0)
                    return null;

                return _repository.GetAppointmentById(appointmentId);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                return null;
            }
        }
        public OperationResult UpdateStatus(int appointmentId, byte status)
        {
            try
            {
                if (appointmentId <= 0)
                    return OperationResult.Failure("Invalid appointment.");

                if (!Enum.IsDefined(typeof(AppointmentStatus), status))
                    return OperationResult.Failure("Invalid status value.");

                _repository.UpdateStatus(appointmentId, status);

                return OperationResult.Success("Status updated successfully.");
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                return OperationResult.Failure(
                    "Unable to update appointment status.");
            }
        }
    }

}
