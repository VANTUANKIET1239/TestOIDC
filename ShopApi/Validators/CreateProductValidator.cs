using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;

namespace ShopApi.Validators;

public class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator(ShopDbContext db)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(2, 200);

        RuleFor(x => x.Price)
            .GreaterThan(0M)
            .LessThan(1_000_000_000M);

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .MustAsync(async (id, ct) => await db.Categories.AnyAsync(c => c.Id == id, ct))
            .WithMessage("Category does not exist.");
    }
}
