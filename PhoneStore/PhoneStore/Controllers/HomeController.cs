using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using PhoneStore.ViewModels;
using System.Diagnostics;

namespace PhoneStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(
            string? keyword,
            string? brand,
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice,
            string? ram,
            string? storage,
            string? color,
            string? sort,
            int page = 1,
            int pageSize = 12)
        {
            keyword = NormalizeText(keyword);
            brand = NormalizeText(brand);
            ram = NormalizeText(ram);
            storage = NormalizeText(storage);
            color = NormalizeText(color);
            sort = NormalizeText(sort);

            if (categoryId <= 0) categoryId = null;
            if (page < 1) page = 1;
            if (pageSize <= 0 || pageSize > 48) pageSize = 12;
            if (string.IsNullOrWhiteSpace(sort)) sort = "popular";

            var productsBase = _context.Products.AsNoTracking();
            var query = _context.Products.Include(p => p.Category).AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(p =>
                    p.Name.Contains(keyword) ||
                    p.Brand.Contains(keyword) ||
                    p.ProductCode.Contains(keyword) ||
                    p.Ram.Contains(keyword) ||
                    p.Storage.Contains(keyword) ||
                    p.Color.Contains(keyword) ||
                    (p.Category != null && p.Category.Name.Contains(keyword)));
            }

            if (!string.IsNullOrWhiteSpace(brand)) query = query.Where(p => p.Brand == brand);
            if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
            if (minPrice.HasValue) query = query.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue) query = query.Where(p => p.Price <= maxPrice.Value);
            if (!string.IsNullOrWhiteSpace(ram)) query = query.Where(p => p.Ram == ram);
            if (!string.IsNullOrWhiteSpace(storage)) query = query.Where(p => p.Storage.Contains(storage));
            if (!string.IsNullOrWhiteSpace(color)) query = query.Where(p => p.Color.Contains(color));

            query = sort.ToLowerInvariant() switch
            {
                "price-asc" => query.OrderBy(p => p.Price).ThenByDescending(p => p.Stock > 0).ThenByDescending(p => p.Id),
                "price-desc" => query.OrderByDescending(p => p.Price).ThenByDescending(p => p.Id),
                "newest" => query.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id),
                "sale" => query.OrderByDescending(p => p.IsFlashSale || (p.OriginalPrice.HasValue && p.OriginalPrice > p.Price)).ThenByDescending(p => p.Id),
                _ => query.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.Stock > 0).ThenByDescending(p => p.Id)
            };

            var totalItems = query.Count();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            if (page > totalPages) page = totalPages;

            var model = new HomeIndexViewModel
            {
                Keyword = keyword,
                Brand = brand,
                CategoryId = categoryId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Ram = ram,
                Storage = storage,
                Color = color,
                Sort = sort,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                Categories = _context.Categories.AsNoTracking().OrderBy(c => c.Name).ToList(),
                Brands = productsBase.Where(p => p.Brand != "").Select(p => p.Brand).Distinct().OrderBy(x => x).ToList(),
                Rams = productsBase.Where(p => p.Ram != "").Select(p => p.Ram).Distinct().OrderBy(x => x).ToList(),
                Storages = SplitOptions(productsBase.Where(p => p.Storage != "").Select(p => p.Storage).ToList()),
                Colors = SplitOptions(productsBase.Where(p => p.Color != "").Select(p => p.Color).ToList()),
                NeedTags = new List<string> { "Chơi game", "Pin trâu", "Chụp ảnh đẹp", "5G", "Màn hình lớn", "Sạc nhanh", "Học tập", "Cao cấp" },
                FlashSaleProducts = _context.Products.Include(p => p.Category).AsNoTracking().Where(p => p.IsFlashSale || p.Stock > 0).OrderByDescending(p => p.IsFlashSale).ThenByDescending(p => p.Id).Take(6).ToList(),
                NewProducts = _context.Products.Include(p => p.Category).AsNoTracking().OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id).Take(8).ToList(),
                FeaturedPosts = _context.BlogPosts.AsNoTracking().Where(x => x.IsPublished).OrderByDescending(x => x.PublishedAt).ThenByDescending(x => x.Id).Take(3).ToList(),
                Products = query.Skip((page - 1) * pageSize).Take(pageSize).ToList()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var product = _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            var relatedProducts = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Id != product.Id && p.CategoryId == product.CategoryId)
                .OrderByDescending(p => p.Stock > 0)
                .ThenByDescending(p => p.IsFeatured)
                .ThenByDescending(p => p.Id)
                .Take(4)
                .ToList();

            if (!relatedProducts.Any())
            {
                relatedProducts = _context.Products
                    .Include(p => p.Category)
                    .Where(p => p.Id != product.Id)
                    .OrderByDescending(p => p.Stock > 0)
                    .ThenByDescending(p => p.Id)
                    .Take(4)
                    .ToList();
            }

            var latestPosts = _context.BlogPosts
                .Where(x => x.IsPublished)
                .OrderByDescending(x => x.PublishedAt)
                .ThenByDescending(x => x.Id)
                .Take(2)
                .ToList();

            var accessoryProducts = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Id != product.Id && p.Stock > 0 && p.Category != null &&
                    (p.Category.Slug.Contains("phu-kien") || p.Category.Name.Contains("Phụ kiện")))
                .OrderBy(p => p.Price)
                .ThenByDescending(p => p.Id)
                .Take(4)
                .ToList();

            if (!accessoryProducts.Any())
            {
                accessoryProducts = _context.Products
                    .Include(p => p.Category)
                    .Where(p => p.Id != product.Id && p.Stock > 0)
                    .OrderBy(p => p.Price)
                    .ThenByDescending(p => p.Id)
                    .Take(4)
                    .ToList();
            }

            ViewBag.RelatedProducts = relatedProducts;
            ViewBag.LatestPosts = latestPosts;
            ViewBag.AccessoryProducts = accessoryProducts;
            return View(product);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private static string NormalizeText(string? value) => string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();

        private static List<string> SplitOptions(IEnumerable<string> values)
        {
            return values
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .SelectMany(v => v.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(v => v)
                .ToList();
        }
    }
}
