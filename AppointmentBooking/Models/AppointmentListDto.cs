using System;
namespace AppointmentBooking.Models
{

    public class AppointmentListDto
    {
        public int AppointmentId { get; set; }
        public string CustomerName { get; set; }
        public string ServiceTitle { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public byte Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
