using System;
using System.Collections.Generic;

namespace ShopApi.DTOs;

public record CustomerResponseDto
{
    public Guid Id { get; init; }
    public required string Email { get; init; }
    public required string FullName { get; init; }
    public DateOnly DateOfBirth { get; init; }
    public DateTime CreatedAt { get; init; }
}
