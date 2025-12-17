namespace RA_Backend.Models
{
    public class Salon
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Area { get; set; } = null!;
        public string City { get; set; } = null!;

        public ICollection<Service> Services { get; set; } = new List<Service>();
        public ICollection<Staff> Staff { get; set; } = new List<Staff>();
    }
}
