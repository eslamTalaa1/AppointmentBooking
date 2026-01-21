using AppointmentBooking.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentBooking.DAL.Interfaces
{
    public interface ICustomerRepository
    {
        List<CustomerDto> GetActiveCustomers();
    }
}
