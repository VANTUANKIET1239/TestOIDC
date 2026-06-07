using System;

namespace ShopApi.DTOs;

public record CategoryResponseDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
}
