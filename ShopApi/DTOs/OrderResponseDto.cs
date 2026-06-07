using System;
using System.Collections.Generic;

namespace ShopApi.DTOs;

public record OrderResponseDto
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public DateTime PlacedAt { get; init; }
    public decimal TotalAmount { get; init; }
    public required string Status { get; init; }
    public List<OrderItemResponseDto> Items { get; init; } = new();
}
