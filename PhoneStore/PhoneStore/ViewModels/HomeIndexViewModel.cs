using PhoneStore.Models;

namespace PhoneStore.ViewModels
{
    public class HomeIndexViewModel
    {
        public string Keyword { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string Ram { get; set; } = string.Empty;
        public string Storage { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Sort { get; set; } = "popular";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalItems { get; set; }
        public int TotalPages => PageSize <= 0 ? 1 : (int)Math.Ceiling(TotalItems / (double)PageSize);

        public List<Category> Categories { get; set; } = new();
        public List<string> Brands { get; set; } = new();
        public List<string> Rams { get; set; } = new();
        public List<string> Storages { get; set; } = new();
        public List<string> Colors { get; set; } = new();
        public List<string> NeedTags { get; set; } = new();
        public List<Product> FlashSaleProducts { get; set; } = new();
        public List<Product> NewProducts { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public List<BlogPost> FeaturedPosts { get; set; } = new();
    }
}
