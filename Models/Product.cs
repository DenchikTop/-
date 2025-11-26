namespace HandMadeMarket.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public double Rating { get; set; }
        public int Reviews { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Seller { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Delivery { get; set; } = string.Empty;
    }
}