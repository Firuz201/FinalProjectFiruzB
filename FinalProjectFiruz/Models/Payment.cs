using FinalProjectFiruz.Enums;
using FinalProjectFiruz.Models.Common;

namespace FinalProjectFiruz.Models;

public class Payment: BaseEntity
{
    public int PurchaseId { get; set; }

    public string Password { get; set; } = string.Empty;

    public string Secret { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public Order Order { get; set; } = null!;

    public int OrderId { get; set; }

    public DateTime CreatedDate { get; set; }

    public PaymentStatuses PaymentStatus { get; set; }
}