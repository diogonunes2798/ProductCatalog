using ProductCatalog.Api.Common;
using ProductCatalog.Api.Contracts.Products;
using ProductCatalog.Api.Domain;
using ProductCatalog.Api.Services;

namespace ProductCatalog.UnitTests;

public sealed class ProductServiceTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task CreateAsync_WithUnknownProductType_ReturnsValidationErrorOnProductTypeId()
    {
        await using var context = _database.CreateContext();
        var service = new ProductService(context);

        var result = await service.CreateAsync(NewRequest("Laptop", productTypeId: 999), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error!.Type);
        Assert.Equal("productTypeId", result.Error.Field);
    }

    [Fact]
    public async Task ListAsync_FiltersByNamePaginatesAndReturnsProductTypeName()
    {
        await using (var arrange = _database.CreateContext())
        {
            var electronics = new ProductType { DisplayName = "Electronics", CodeName = "electronics" };
            arrange.Products.AddRange(
                NewProduct("Laptop Air", electronics),
                NewProduct("Laptop Pro", electronics),
                NewProduct("Phone", electronics));
            await arrange.SaveChangesAsync();
        }

        await using var context = _database.CreateContext();
        var service = new ProductService(context);

        var page = await service.ListAsync(
            new ProductQuery { Name = "laptop", Page = 2, PageSize = 1 }, CancellationToken.None);

        Assert.Equal(2, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
        var product = Assert.Single(page.Items);
        Assert.Equal("Laptop Pro", product.DisplayName); // ordenado por nome
        Assert.Equal("Electronics", product.ProductTypeName);
    }

    private static ProductRequest NewRequest(string name, int productTypeId) => new()
    {
        DisplayName = name,
        CodeName = name.ToLowerInvariant(),
        Price = 10m,
        Description = "",
        Tags = ["tag"],
        ProductTypeId = productTypeId
    };

    private static Product NewProduct(string name, ProductType type) => new()
    {
        DisplayName = name,
        CodeName = name.ToLowerInvariant(),
        Price = 10m,
        Description = "",
        Tags = [],
        ProductType = type
    };
}