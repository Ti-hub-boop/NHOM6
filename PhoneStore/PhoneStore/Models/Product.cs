using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStore.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Thông số kỹ thuật cho website bán điện thoại.
        public string Ram { get; set; } = string.Empty;
        public string Storage { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Screen { get; set; } = string.Empty;
        public string Camera { get; set; } = string.Empty;
        public string Battery { get; set; } = string.Empty;
        public string Chip { get; set; } = string.Empty;
        public string OperatingSystem { get; set; } = string.Empty;
        public bool IsFeatured { get; set; }
        public bool IsFlashSale { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public string SafeImageUrl => string.IsNullOrWhiteSpace(ImageUrl) ? "/images/no-image.svg" : ImageUrl;

        [NotMapped]
        public decimal DisplayOriginalPrice => OriginalPrice.HasValue && OriginalPrice.Value > Price
            ? OriginalPrice.Value
            : Math.Ceiling((Price * 1.12m) / 1000m) * 1000m;

        [NotMapped]
        public int DiscountPercent
        {
            get
            {
                var oldPrice = DisplayOriginalPrice;
                return oldPrice <= 0 ? 0 : Math.Max(0, (int)Math.Round((oldPrice - Price) / oldPrice * 100m));
            }
        }

        public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
        public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    }
}
