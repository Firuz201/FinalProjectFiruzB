using FinalProjectFiruz.Models.Common;

namespace FinalProjectFiruz.Models
{
    public class OrderItem : BaseEntity
    {
        public Order Order { get; set; } = null!;
        public int OrderId { get; set; }

        public Product Product { get; set; } = null!;
        public int ProductId { get; set; }
        public int Count { get; set; }
        public decimal StaticPrice { get; set; }
    }
}
