namespace ProductCatalog.Api.Contracts.Products;

public sealed record ProductResponse(
    int Id,
    string DisplayName,
    string CodeName,
    decimal Price,
    string Description,
    List<string> Tags,
    int ProductTypeId,
    string ProductTypeName,
    DateTime CreationDatetime,
    DateTime LastUpdateDatetime);