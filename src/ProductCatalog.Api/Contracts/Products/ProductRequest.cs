using System.ComponentModel.DataAnnotations;
using ProductCatalog.Api.Validation;

namespace ProductCatalog.Api.Contracts.Products;

public sealed record ProductRequest
{
    [Required, MaxLength(512)]
    public string? DisplayName { get; init; }

    [Required, MaxLength(512)]
    public string? CodeName { get; init; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "The price must be non-negative.")]
    public decimal? Price { get; init; }

    // O schema não tem minLength, por isso uma descrição vazia é aceite.
    [Required(AllowEmptyStrings = true), MaxLength(2048)]
    public string? Description { get; init; }

    [Required, NoEmptyItems]
    public List<string>? Tags { get; init; }

    [Required]
    public int? ProductTypeId { get; init; }
}