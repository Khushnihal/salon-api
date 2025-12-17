namespace RA_Backend.Models
{
    public class Service
    {
        public int Id { get; set; }
        public int SalonId { get; set; }
        public string Category { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Duration { get; set; } = null!;

        public Salon? Salon { get; set; }
    }
}
