using System;

namespace ShopApi.DTOs;

public record UpdateCustomerDto
{
    public Guid Id { get; init; }
    public required string Email { get; init; }
    public required string FullName { get; init; }
    public DateOnly DateOfBirth { get; init; }
}
