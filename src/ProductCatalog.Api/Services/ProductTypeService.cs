using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Api.Common;
using ProductCatalog.Api.Contracts.ProductTypes;
using ProductCatalog.Api.Data;
using ProductCatalog.Api.Domain;

namespace ProductCatalog.Api.Services;

public interface IProductTypeService
{
    Task<IReadOnlyList<ProductTypeResponse>> ListAsync(CancellationToken ct);
    Task<Result<ProductTypeResponse>> GetAsync(int id, CancellationToken ct);
    Task<ProductTypeResponse> CreateAsync(ProductTypeRequest request, CancellationToken ct);
    Task<Result<ProductTypeResponse>> UpdateAsync(int id, ProductTypeRequest request, CancellationToken ct);
    Task<Error?> DeleteAsync(int id, CancellationToken ct);
}

public sealed class ProductTypeService(AppDbContext db, ILogger<ProductTypeService> logger) : IProductTypeService
{
    private static readonly Expression<Func<ProductType, ProductTypeResponse>> Projection =
        pt => new ProductTypeResponse(pt.Id, pt.DisplayName, pt.CodeName, pt.CreationDatetime, pt.LastUpdateDatetime);

    private static readonly Func<ProductType, ProductTypeResponse> ToResponse = Projection.Compile();

    public async Task<IReadOnlyList<ProductTypeResponse>> ListAsync(CancellationToken ct)
        => await db.ProductTypes.AsNoTracking()
            .OrderBy(pt => pt.Id)
            .Select(Projection)
            .ToListAsync(ct);

    public async Task<Result<ProductTypeResponse>> GetAsync(int id, CancellationToken ct)
    {
        var productType = await db.ProductTypes.AsNoTracking()
            .Where(pt => pt.Id == id)
            .Select(Projection)
            .FirstOrDefaultAsync(ct);

        if (productType is null) return NotFound(id);
        return productType;
    }

    public async Task<ProductTypeResponse> CreateAsync(ProductTypeRequest request, CancellationToken ct)
    {
        var productType = new ProductType
        {
            DisplayName = request.DisplayName!,
            CodeName = request.CodeName!
        };

        db.ProductTypes.Add(productType);
        await db.SaveChangesAsync(ct);
        return ToResponse(productType);
    }

    public async Task<Result<ProductTypeResponse>> UpdateAsync(int id, ProductTypeRequest request, CancellationToken ct)
    {
        var productType = await db.ProductTypes.FindAsync([id], ct);
        if (productType is null) return NotFound(id);

        productType.DisplayName = request.DisplayName!;
        productType.CodeName = request.CodeName!;
        await db.SaveChangesAsync(ct);
        return ToResponse(productType);
    }

    public async Task<Error?> DeleteAsync(int id, CancellationToken ct)
    {
        var productType = await db.ProductTypes.FindAsync([id], ct);
        if (productType is null) return NotFound(id);

        if (await db.Products.AnyAsync(p => p.ProductTypeId == id, ct))
            return HasProducts(id);

        db.ProductTypes.Remove(productType);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            logger.LogWarning(ex,
                "Delete of product type {ProductTypeId} was blocked by the foreign key (concurrent product creation).",
                id);
            return HasProducts(id);
        }
        return null;
    }

    private static Error NotFound(int id) => Error.NotFound($"Product type {id} was not found.");

    private static Error HasProducts(int id) =>
        Error.Conflict($"Product type {id} cannot be deleted because it still has associated products.");
}