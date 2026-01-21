using AppointmentBooking.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentBooking.Services.Interfaces
{
    public interface ICustomerService
    {
        List<CustomerDto> GetActiveCustomers();
    }
}
