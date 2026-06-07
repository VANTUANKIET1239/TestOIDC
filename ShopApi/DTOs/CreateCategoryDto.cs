using System;

namespace ShopApi.DTOs;

public record CreateCategoryDto
{
    public required string Name { get; init; }
}
