using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Api.Contracts.ProductTypes;

// Usado no POST e no PUT
public sealed record ProductTypeRequest
{
    [Required, MaxLength(512)]
    public string? DisplayName { get; init; }

    [Required, MaxLength(512)]
    public string? CodeName { get; init; }
}