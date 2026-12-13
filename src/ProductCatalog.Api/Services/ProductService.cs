using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Api.Common;
using ProductCatalog.Api.Contracts;
using ProductCatalog.Api.Contracts.Products;
using ProductCatalog.Api.Data;
using ProductCatalog.Api.Domain;

namespace ProductCatalog.Api.Services;

public interface IProductService
{
    Task<PagedResponse<ProductResponse>> ListAsync(ProductQuery query, CancellationToken ct);
    Task<Result<ProductResponse>> GetAsync(int id, CancellationToken ct);
    Task<Result<ProductResponse>> CreateAsync(ProductRequest request, CancellationToken ct);
    Task<Result<ProductResponse>> UpdateAsync(int id, ProductRequest request, CancellationToken ct);
    Task<Error?> DeleteAsync(int id, CancellationToken ct);
}

public sealed class ProductService(AppDbContext db) : IProductService
{
    // Traduzida para SQL: SELECT p.*, pt.DisplayName FROM Products p INNER JOIN ProductTypes pt ...
    private static readonly Expression<Func<Product, ProductResponse>> Projection =
        p => new ProductResponse(
            p.Id, p.DisplayName, p.CodeName, p.Price, p.Description, p.Tags,
            p.ProductTypeId, p.ProductType.DisplayName,
            p.CreationDatetime, p.LastUpdateDatetime);

    private static readonly Func<Product, ProductResponse> ToResponse = Projection.Compile();

    public async Task<PagedResponse<ProductResponse>> ListAsync(ProductQuery query, CancellationToken ct)
    {
        var products = db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Name))
        {
            var pattern = $"%{EscapeLike(query.Name.Trim())}%";
            products = products.Where(p => EF.Functions.Like(p.DisplayName, pattern, "\\"));
        }

        var totalCount = await products.CountAsync(ct);

        var items = await products
            .OrderBy(p => p.DisplayName).ThenBy(p => p.Id) // ordem estável = paginação estável
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(Projection)
            .ToListAsync(ct);

        return new PagedResponse<ProductResponse>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<Result<ProductResponse>> GetAsync(int id, CancellationToken ct)
    {
        var product = await db.Products.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(Projection)
            .FirstOrDefaultAsync(ct);

        if (product is null) return ProductNotFound(id);
        return product;
    }

    public async Task<Result<ProductResponse>> CreateAsync(ProductRequest request, CancellationToken ct)
    {
        var productTypeId = request.ProductTypeId!.Value;
        var productType = await db.ProductTypes.FindAsync([productTypeId], ct);
        if (productType is null) return ProductTypeNotFound(productTypeId);

        var product = new Product
        {
            DisplayName = request.DisplayName!,
            CodeName = request.CodeName!,
            Price = request.Price!.Value,
            Description = request.Description!,
            Tags = request.Tags!,
            ProductTypeId = productType.Id,
            ProductType = productType
        };

        db.Products.Add(product);
        await db.SaveChangesAsync(ct);
        return ToResponse(product);
    }

    public async Task<Result<ProductResponse>> UpdateAsync(int id, ProductRequest request, CancellationToken ct)
    {
        var product = await db.Products.FindAsync([id], ct);
        if (product is null) return ProductNotFound(id);

        var productTypeId = request.ProductTypeId!.Value;
        var productType = await db.ProductTypes.FindAsync([productTypeId], ct);
        if (productType is null) return ProductTypeNotFound(productTypeId);

        product.DisplayName = request.DisplayName!;
        product.CodeName = request.CodeName!;
        product.Price = request.Price!.Value;
        product.Description = request.Description!;
        product.Tags = request.Tags!;
        product.ProductTypeId = productType.Id;
        product.ProductType = productType;

        await db.SaveChangesAsync(ct);
        return ToResponse(product);
    }

    public async Task<Error?> DeleteAsync(int id, CancellationToken ct)
    {
        var product = await db.Products.FindAsync([id], ct);
        if (product is null) return ProductNotFound(id);

        db.Products.Remove(product);
        await db.SaveChangesAsync(ct);
        return null;
    }

    // Evita que "%" ou "_" escritos pelo utilizador funcionem como wildcards.
    private static string EscapeLike(string value)
        => value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    private static Error ProductNotFound(int id) => Error.NotFound($"Product {id} was not found.");

    private static Error ProductTypeNotFound(int id) =>
        Error.Validation("productTypeId", $"Product type {id} does not exist.");
}