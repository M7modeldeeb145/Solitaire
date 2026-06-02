namespace Solitaire.Domain.Entities.Models
{
    public class Customer : MainBaseEntity
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string NationalId { get; set; }
        public string Notes { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
