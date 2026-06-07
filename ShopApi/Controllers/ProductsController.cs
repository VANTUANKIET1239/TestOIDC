using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Models;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/products")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly ShopDbContext _db;
    private readonly IMapper _mapper;

    public ProductsController(ShopDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetList(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool desc = false,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Products.Include(p => p.Category).AsNoTracking();

        // sorting
        sortBy = sortBy?.ToLowerInvariant() ?? "name";
        query = (sortBy) switch
        {
            "price" => desc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            "stock" => desc ? query.OrderByDescending(p => p.Stock) : query.OrderBy(p => p.Stock),
            "category" => desc ? query.OrderByDescending(p => p.Category!.Name) : query.OrderBy(p => p.Category!.Name),
            _ => desc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
        };

        var total = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        Response.Headers["X-Total-Count"] = total.ToString();
        Response.Headers["X-Page"] = page.ToString();
        Response.Headers["X-Page-Size"] = pageSize.ToString();

        var dto = _mapper.Map<List<ProductResponseDto>>(items);
        return Ok(dto);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponseDto>> GetById(Guid id, CancellationToken ct)
    {
        var entity = await _db.Products.Include(p => p.Category).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity is null)
        {
            return NotFound(new ProblemDetails { Title = "Not Found", Status = 404, Detail = "Product not found." });
        }

        var dto = _mapper.Map<ProductResponseDto>(entity);
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponseDto>> Create([FromBody] CreateProductDto createDto, CancellationToken ct)
    {
        var entity = _mapper.Map<Product>(createDto);
        _db.Products.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<ProductResponseDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto updateDto, CancellationToken ct)
    {
        if (updateDto.Id != id)
        {
            return BadRequest(new ProblemDetails { Title = "Bad Request", Status = 400, Detail = "Id in body does not match route." });
        }

        var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity is null)
        {
            return NotFound(new ProblemDetails { Title = "Not Found", Status = 404, Detail = "Product not found." });
        }

        _mapper.Map(updateDto, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var entity = await _db.Products.FindAsync(new object[] { id }, ct);
        if (entity is null)
        {
            return NotFound(new ProblemDetails { Title = "Not Found", Status = 404, Detail = "Product not found." });
        }

        _db.Products.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
