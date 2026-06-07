using System;

namespace ShopApi.DTOs;

public record CreateOrderDto
{
    public Guid CustomerId { get; init; }
    public decimal TotalAmount { get; init; }
    public required string Status { get; init; }
}
