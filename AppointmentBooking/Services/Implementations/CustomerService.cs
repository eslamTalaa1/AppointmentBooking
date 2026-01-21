using AppointmentBooking.DAL.Interfaces;
using AppointmentBooking.Models;
using AppointmentBooking.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppointmentBooking.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public List<CustomerDto> GetActiveCustomers()
        {
            try
            {
                return _repository.GetActiveCustomers();
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                return new List<CustomerDto>();
            }
        }
    }
}