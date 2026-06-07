using System;

namespace ShopApi.DTOs;

public record CreateOrderItemDto
{
    public Guid OrderId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}
