namespace ProductSearch.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string SKU { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public bool AvailabilityStatus { get; set; }
        public double CustomerRating { get; set; }
        public string AvailableColor { get; set; } = string.Empty;
        public string AvailableSize { get; set; } = string.Empty;
    }
}
