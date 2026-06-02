using Solitaire.Domain.Entities;
using Solitaire.Domain.Entities.Models;

public class BookingCancellation : MainBaseEntity
{
    public long BookingId { get; set; }
    public Booking Booking { get; set; }

    public decimal PenaltyAmount { get; set; }

    public decimal RefundAmount { get; set; }

    public string Reason { get; set; }

    public long ApprovedById { get; set; }
    public User ApprovedBy { get; set; }
}