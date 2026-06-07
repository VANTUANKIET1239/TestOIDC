using System;

namespace ShopApi.DTOs;

public record ProductResponseDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public Guid CategoryId { get; init; }
    public string? CategoryName { get; init; }
}
