namespace ShopApi.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public required string Status { get; set; }

    public Customer? Customer { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}
