using System.ComponentModel.DataAnnotations.Schema;

namespace GreenSite.Model
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }

        public List<OrderItem> Items { get; set; } = new();
    }
}
