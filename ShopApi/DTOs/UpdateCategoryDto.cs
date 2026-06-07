using System;

namespace ShopApi.DTOs;

public record UpdateCategoryDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
}
