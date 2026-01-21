namespace AppointmentBooking.Models
{
    public class ServiceDto
    {
        public int ServiceId { get; set; }
        public string Title { get; set; }
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
    }

}
