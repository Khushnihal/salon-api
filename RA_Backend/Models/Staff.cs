namespace RA_Backend.Models
{
    public class Staff
    {
        public int Id { get; set; }
        public int SalonId { get; set; }
        public string Name { get; set; } = null!;
        public string Role { get; set; } = null!;

        public Salon? Salon { get; set; }
    }
}
