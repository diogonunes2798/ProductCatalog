namespace ProductCatalog.Api.Contracts.ProductTypes;

public sealed record ProductTypeResponse(
    int Id,
    string DisplayName,
    string CodeName,
    DateTime CreationDatetime,
    DateTime LastUpdateDatetime);