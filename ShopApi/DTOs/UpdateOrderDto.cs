using System;

namespace ShopApi.DTOs;

public record UpdateOrderDto
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public decimal TotalAmount { get; init; }
    public required string Status { get; init; }
}
