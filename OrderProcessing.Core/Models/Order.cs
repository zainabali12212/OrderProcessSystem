
namespace OrderProcessing.Core.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}