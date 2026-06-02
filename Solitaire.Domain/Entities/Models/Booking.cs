namespace Solitaire.Domain.Entities.Models
{
    public class Booking : MainBaseEntity
    {
        public string BookingNumber { get; set; }

        public long CustomerId { get; set; }
        public Customer Customer { get; set; }

        public long HallId { get; set; }
        public Hall Hall { get; set; }

        public DateTime BookingDate { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public int GuestsCount { get; set; }

        public decimal BasePrice { get; set; }
        public decimal ServicesPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal FinalPrice { get; set; }

        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }

        public BookingStatus Status { get; set; }

        public string Notes { get; set; }

        public ICollection<BookingService> Services { get; set; }
        public ICollection<BookingPayment> Payments { get; set; }
    }
}
