using System;
namespace AppointmentBooking.Models
{

    public class AppointmentDetailsDto
    {
        public int AppointmentId { get; set; }
        public string FullName { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Title { get; set; }
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public byte Status { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

}
