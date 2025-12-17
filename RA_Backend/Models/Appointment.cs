namespace RA_Backend.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public int SalonId { get; set; }
        public int ServiceId { get; set; }
        public int? StaffId { get; set; }

        public DateTime Date { get; set; }      // just the day
        public TimeSpan StartTime { get; set; } // e.g. 10:30

        public string CustomerName { get; set; } = null!;
        public string CustomerPhone { get; set; } = null!;

        public string Status { get; set; } = "Booked";

        public Salon? Salon { get; set; }
        public Service? Service { get; set; }
        public Staff? Staff { get; set; }
    }
}
