using FinalProjectFiruz.Models.Common;

namespace FinalProjectFiruz.Models;

public class Order : BaseEntity
{
    public AppUser AppUser { get; set; } = null!;

    public Guid AppUserId {  get; set; }

    public DateTime CreatedDate { get; set; }

    public string Country { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string PostCode { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public ICollection<OrderItem> OrderItems { get; set; } = [];

    public ICollection<Payment> Payments { get; set; } = [];
}
