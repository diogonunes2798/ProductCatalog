namespace ProductCatalog.Api.Domain
{
    public class ProductType : IAuditable
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string CodeName { get; set; } = string.Empty;
        public DateTime CreationDatetime { get; set; }
        public DateTime LastUpdateDatetime { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
