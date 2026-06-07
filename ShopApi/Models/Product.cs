namespace ShopApi.Models;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public Guid CategoryId { get; set; }

    public Category? Category { get; set; }
    public List<OrderItem> OrderItems { get; set; } = new();
}
