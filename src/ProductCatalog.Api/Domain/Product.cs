namespace ProductCatalog.Api.Domain
{
    public class Product : IAuditable
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string CodeName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = [];

        public int ProductTypeId { get; set; }
        public ProductType ProductType { get; set; } = null!;

        public DateTime CreationDatetime { get; set; }
        public DateTime LastUpdateDatetime { get; set; }
    }
}
