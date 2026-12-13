using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using ProductCatalog.Api.Common;
using ProductCatalog.Api.Data;
using ProductCatalog.Api.Domain;
using ProductCatalog.Api.Services;

namespace ProductCatalog.UnitTests;

public sealed class ProductTypeServiceTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task DeleteAsync_WhenProductTypeHasProducts_ReturnsConflictAndKeepsIt()
    {
        int productTypeId;
        await using (var arrange = _database.CreateContext())
        {
            var productType = new ProductType { DisplayName = "Electronics", CodeName = "electronics" };
            arrange.Products.Add(new Product
            {
                DisplayName = "Laptop",
                CodeName = "laptop",
                Price = 10m,
                Description = "",
                Tags = ["pc"],
                ProductType = productType
            });
            await arrange.SaveChangesAsync();
            productTypeId = productType.Id;
        }

        await using var context = _database.CreateContext();
        var service = CreateService(context);

        var error = await service.DeleteAsync(productTypeId, CancellationToken.None);

        Assert.NotNull(error);
        Assert.Equal(ErrorType.Conflict, error.Type);
        Assert.True(await context.ProductTypes.AnyAsync(pt => pt.Id == productTypeId));
    }

    [Fact]
    public async Task DeleteAsync_WhenProductTypeDoesNotExist_ReturnsNotFound()
    {
        await using var context = _database.CreateContext();
        var service = CreateService(context);

        var error = await service.DeleteAsync(42, CancellationToken.None);

        Assert.NotNull(error);
        Assert.Equal(ErrorType.NotFound, error.Type);
    }

    [Fact]
    public async Task UpdateAsync_KeepsCreationDateAndRefreshesLastUpdate()
    {
        await using var context = _database.CreateContext();
        var service = CreateService(context);
        var created = await service.CreateAsync(
            new() { DisplayName = "Books", CodeName = "books" }, CancellationToken.None);

        _database.Time.Advance(TimeSpan.FromHours(1));
        var result = await service.UpdateAsync(
            created.Id, new() { DisplayName = "Books & Comics", CodeName = "books" }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(created.CreationDatetime, result.Value!.CreationDatetime);
        Assert.Equal(created.CreationDatetime.AddHours(1), result.Value.LastUpdateDatetime);
    }

    private static ProductTypeService CreateService(AppDbContext context)
        => new(context, NullLogger<ProductTypeService>.Instance);
}