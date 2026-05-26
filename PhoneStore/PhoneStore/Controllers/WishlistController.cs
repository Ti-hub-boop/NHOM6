using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;

namespace PhoneStore.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WishlistController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var userId = GetCurrentUserId();
            var items = _context.WishlistItems
                .Include(w => w.Product)
                .ThenInclude(p => p!.Category)
                .Where(w => w.UserAccountId == userId)
                .OrderByDescending(w => w.CreatedAt)
                .ToList();
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int productId, string? returnUrl = null)
        {
            var userId = GetCurrentUserId();
            var exists = _context.Products.Any(p => p.Id == productId);
            if (!exists)
            {
                TempData["ErrorMessage"] = "Sản phẩm không tồn tại.";
                return RedirectToAction("Index", "Home");
            }

            var alreadyAdded = _context.WishlistItems.Any(w => w.UserAccountId == userId && w.ProductId == productId);
            if (!alreadyAdded)
            {
                _context.WishlistItems.Add(new WishlistItem { UserAccountId = userId, ProductId = productId, CreatedAt = DateTime.Now });
                _context.SaveChanges();
            }
            TempData["SuccessMessage"] = "Đã lưu sản phẩm yêu thích.";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var userId = GetCurrentUserId();
            var item = _context.WishlistItems.FirstOrDefault(w => w.UserAccountId == userId && w.ProductId == productId);
            if (item != null)
            {
                _context.WishlistItems.Remove(item);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        private int GetCurrentUserId()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out var id) ? id : 0;
        }
    }
}
