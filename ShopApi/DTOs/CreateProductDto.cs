using System;

namespace ShopApi.DTOs;

public record CreateProductDto
{
    public required string Name { get; init; }
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public Guid CategoryId { get; init; }
}
