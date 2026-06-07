# Lab 2.2 — REST API + DTO + AutoMapper

## Bài toán

Trên 5 entity có sẵn → sinh DTO + AutoMapper + ProductsController CRUD + FluentValidation + Swagger.

## Kiến trúc target

```mermaid
flowchart LR
    Client[HTTP Client] -->|JSON DTO| Ctrl[ProductsController]
    Ctrl -->|map| Map1[IMapper]
    Map1 -->|Entity| Svc[ShopDbContext]
    Svc -->|EF Core| DB[(SQLite)]
    Svc -->|Entity| Map2[IMapper]
    Map2 -->|Response DTO| Ctrl
    Ctrl -->|JSON| Client

    Val[FluentValidation] -.->|validate| Ctrl
```

## Setup

```powershell
cd C:\Documents\Training\GithubCopilot\Slides\Assets\labs\lab-2.2\ShopApi
dotnet restore
dotnet build
```

Folder đã pre-populated `Models/` + `Data/ShopDbContext` (học viên Lab 2.1 chậm vẫn vào được).

## Bước 1 — Cài package

```powershell
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection --version 12.0.1
dotnet add package FluentValidation.AspNetCore --version 11.3.0
dotnet add package Swashbuckle.AspNetCore --version 6.5.0
```

## Bước 2 — Sinh DTO

Edit Mode:

```text
[CONTEXT] Project ShopApi đã có 5 entity trong Models/
(#file:Models/Customer.cs #file:Models/Order.cs #file:Models/OrderItem.cs
 #file:Models/Product.cs #file:Models/Category.cs).

[GOAL] Sinh DTO cho mỗi entity vào folder DTOs/.

[CONSTRAINT]
- Mỗi entity 3 DTO: Create, Update, Response
- C# 11 record
- CreateXxx KHÔNG có Id
- UpdateXxx có Id required
- XxxResponse có TẤT CẢ field của entity (gồm field thời gian SẴN CÓ: Customer→CreatedAt, Order→PlacedAt; Product/Category/OrderItem KHÔNG có timestamp — đừng thêm)
- DateTime UTC → ISO 8601
- OrderResponse có List<OrderItemResponse> Items
- ProductResponse có CategoryName (denormalize)
[FORMAT] Mỗi file riêng, namespace ShopApi.DTOs
```

## Bước 3 — AutoMapper Profile

```text
Tạo Mappings/MappingProfile.cs : AutoMapper.Profile.
Map: CreateXxx → Entity (ignore Id; set timestamp cho entity CÓ: Customer.CreatedAt / Order.PlacedAt = UtcNow)
     UpdateXxx → Entity (giữ nguyên timestamp gốc nếu entity có — ignore field đó)
     Entity    → XxxResponse (project navigation)
(Product/Category/OrderItem không có field thời gian → không ForMember timestamp cho chúng)

Đăng ký vào Program.cs.
```

## Bước 4 — ProductsController

Tạo `Controllers/ProductsController.cs` rỗng. **Inline Chat** (`Ctrl+I`):

```text
Tạo ProductsController : ControllerBase với:
- Route api/products, [ApiController], [Produces("application/json")]
- 5 endpoint CRUD trả về DTO (KHÔNG leak entity)
- Inject ShopDbContext, IMapper qua primary constructor
- Async + CancellationToken ct
- Return ActionResult<T>
- POST → 201 + Location header
- PUT → 204 NoContent
- DELETE → 204 hoặc 404
- GET list: ?page=1&pageSize=20 (max 100) + sortBy + desc
- AsNoTracking() cho read
- ProblemDetails (RFC 7807) cho error
```

## Bước 5 — FluentValidation

```text
Tạo Validators/CreateProductValidator : AbstractValidator<CreateProductDto>:
- Name: NotEmpty, length 2-200
- Price: > 0, < 1_000_000_000
- Stock: >= 0
- CategoryId: NotEmpty, MustAsync(exist in DB)

Đăng ký Program.cs:
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();
```

## Bước 6 — Run + Test

```powershell
# Cần EF CLI tool (1 lần/máy): dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Mở `https://localhost:7xxx/swagger`:

- POST `/api/products` valid → 201 + Location header
- GET `/api/products?page=1&pageSize=20` → 200 + pagination
- GET invalid guid → 404 + ProblemDetails
- POST Price=0 → 400 + ValidationProblemDetails

## Done khi

- Swagger UI có 5 endpoint, test PASS
- Response chỉ chứa DTO, không entity raw
- Pagination metadata có total/page/pageSize
