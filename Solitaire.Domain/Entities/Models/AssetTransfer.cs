using Solitaire.Domain.Entities;
using Solitaire.Domain.Entities.Models;

public class AssetTransfer : MainBaseEntity
{
    public long AssetId { get; set; }
    public Asset Asset { get; set; }

    public long FromHallId { get; set; }
    public Hall FromHall { get; set; }

    public long ToHallId { get; set; }
    public Hall ToHall { get; set; }

    public DateTime TransferDate { get; set; }

    public string Notes { get; set; }
}