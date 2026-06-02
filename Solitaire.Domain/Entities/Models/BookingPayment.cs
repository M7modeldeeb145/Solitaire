using Solitaire.Domain.Entities;
using Solitaire.Domain.Entities.Models;

public class BookingPayment : MainBaseEntity
{
    public long BookingId { get; set; }
    public Booking Booking { get; set; }

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; }

    public string ReferenceNumber { get; set; }

    public DateTime PaidAt { get; set; }
}