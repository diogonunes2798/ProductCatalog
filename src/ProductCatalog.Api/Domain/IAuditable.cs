namespace ProductCatalog.Api.Domain
{
    public interface IAuditable
    {
        DateTime CreationDatetime { get; set; }
        DateTime LastUpdateDatetime { get; set; }
    }
}
