using System.ComponentModel.DataAnnotations.Schema;

namespace GreenSite.Model
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int PlantId { get; set; }
        public string PlantName { get; set; } = null!;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
