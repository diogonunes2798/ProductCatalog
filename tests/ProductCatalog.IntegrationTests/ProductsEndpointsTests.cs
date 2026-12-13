using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ProductCatalog.Api.Contracts;
using ProductCatalog.Api.Contracts.Products;
using ProductCatalog.Api.Contracts.ProductTypes;

namespace ProductCatalog.IntegrationTests;

public sealed class ProductsEndpointsTests(ProductCatalogApiFactory factory)
    : IClassFixture<ProductCatalogApiFactory>
{
    [Fact]
    public async Task CreateAndList_ReturnsProductTypeNameAndPagination()
    {
        var client = AuthenticatedClient();
        var name = $"Laptop-{Guid.NewGuid():N}"; // nome único: a BD é partilhada pela classe
        var productType = await CreateProductTypeAsync(client);

        var create = await client.PostAsJsonAsync("/api/products", new
        {
            displayName = name,
            codeName = name,
            price = 1499.90m,
            description = "14-inch",
            tags = new[] { "laptop" },
            productTypeId = productType.Id
        });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        Assert.NotNull(create.Headers.Location);

        var page = await client.GetFromJsonAsync<PagedResponse<ProductResponse>>(
            $"/api/products?name={name}&page=1&pageSize=5");

        Assert.NotNull(page);
        Assert.Equal(1, page.TotalCount);
        var product = Assert.Single(page.Items);
        Assert.Equal(productType.DisplayName, product.ProductTypeName);
    }

    [Fact]
    public async Task DeleteProductType_WithProducts_Returns409()
    {
        var client = AuthenticatedClient();
        var productType = await CreateProductTypeAsync(client);
        var create = await client.PostAsJsonAsync("/api/products", new
        {
            displayName = "Phone",
            codeName = "phone",
            price = 10m,
            description = "",
            tags = Array.Empty<string>(),
            productTypeId = productType.Id
        });
        create.EnsureSuccessStatusCode();

        var delete = await client.DeleteAsync($"/api/product-types/{productType.Id}");

        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
        Assert.Equal("application/problem+json", delete.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task CreateProductType_WithReadOnlyField_Returns400()
    {
        var response = await AuthenticatedClient().PostAsJsonAsync("/api/product-types",
            new { id = 99, displayName = "X", codeName = "x" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateProductType_WithoutToken_Returns401()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/product-types",
            new { displayName = "X", codeName = "x" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private HttpClient AuthenticatedClient()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(TestAuthHandler.SchemeName);
        return client;
    }

    private static async Task<ProductTypeResponse> CreateProductTypeAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/product-types",
            new { displayName = "Electronics", codeName = "electronics" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ProductTypeResponse>())!;
    }
}