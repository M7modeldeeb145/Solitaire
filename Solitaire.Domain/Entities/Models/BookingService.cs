using Solitaire.Domain.Entities;
using Solitaire.Domain.Entities.Models;

public class BookingService : MainBaseEntity
{
    public long BookingId { get; set; }
    public Booking Booking { get; set; }

    public long ProductId { get; set; }
    public Product Product { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }
}