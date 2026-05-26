using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Extensions;

namespace PhoneStore.Controllers
{
    public class CompareController : Controller
    {
        private const string CompareSessionKey = "PHONESTORE_COMPARE";
        private readonly ApplicationDbContext _context;

        public CompareController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var ids = GetCompareIds();
            var products = _context.Products
                .Include(p => p.Category)
                .Where(p => ids.Contains(p.Id))
                .ToList()
                .OrderBy(p => ids.IndexOf(p.Id))
                .ToList();
            return View(products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int productId, string? returnUrl = null)
        {
            var exists = _context.Products.Any(p => p.Id == productId);
            if (!exists)
            {
                TempData["ErrorMessage"] = "Sản phẩm không tồn tại.";
                return RedirectToAction("Index", "Home");
            }

            var ids = GetCompareIds();
            if (!ids.Contains(productId))
            {
                if (ids.Count >= 3)
                {
                    TempData["ErrorMessage"] = "Chỉ được so sánh tối đa 3 sản phẩm.";
                }
                else
                {
                    ids.Add(productId);
                    SaveCompareIds(ids);
                    TempData["SuccessMessage"] = "Đã thêm sản phẩm vào danh sách so sánh.";
                }
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var ids = GetCompareIds();
            ids.Remove(productId);
            SaveCompareIds(ids);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CompareSessionKey);
            return RedirectToAction("Index");
        }

        private List<int> GetCompareIds() => HttpContext.Session.GetObject<List<int>>(CompareSessionKey) ?? new List<int>();
        private void SaveCompareIds(List<int> ids) => HttpContext.Session.SetObject(CompareSessionKey, ids.Distinct().Take(3).ToList());
    }
}
