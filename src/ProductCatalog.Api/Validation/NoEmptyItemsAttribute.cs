using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class NoEmptyItemsAttribute()
    : ValidationAttribute("The field {0} must not contain empty items.")
{
    // null é válido aqui; o [Required] trata desse caso.
    public override bool IsValid(object? value)
        => value is not IEnumerable<string?> items
           || items.All(item => !string.IsNullOrWhiteSpace(item));
}