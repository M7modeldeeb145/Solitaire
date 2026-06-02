namespace Solitaire.Domain.Entities
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Completed,
        Cancelled,
        Transferred
    }
    public enum InventoryTransactionType
    {
        Purchase,
        Sale,
        BookingConsumption,
        Adjustment,
        Damage,
        Transfer
    }
    public enum CashTransactionType
    {
        Deposit,
        Withdraw,
        BookingPayment,
        OrderPayment,
        Expense
    }
}
