/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Controllers/TradeInController.cs
 * Tầng xử lý     : Controller - xử lý request, nghiệp vụ và điều hướng
 * Người phụ trách: Việt Anh
 * Chức năng      : Xử lý chức năng thu cũ lên đời cho khách hàng.
 * Cách hoạt động : GET hiển thị form định giá máy cũ; POST nhận dữ liệu, tính giá thu dự kiến, lưu phiếu và chuyển sang trang kết quả.
 * ========================================================= */

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using PhoneStore.ViewModels;

namespace PhoneStore.Controllers
{
    /// <summary>
    /// Controller này biến banner “Thu cũ lên đời” thành chức năng thật.
    /// </summary>
    public class TradeInController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TradeInController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(int? targetProductId)
        {
            var model = new TradeInViewModel();
            HydrateTargetProduct(model, targetProductId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(TradeInViewModel model)
        {
            model.CustomerName = Normalize(model.CustomerName);
            model.PhoneNumber = Normalize(model.PhoneNumber);
            model.OldDeviceName = Normalize(model.OldDeviceName);
            model.Brand = Normalize(model.Brand);
            model.Storage = Normalize(model.Storage);
            model.Condition = Normalize(model.Condition);
            model.ScreenStatus = Normalize(model.ScreenStatus);
            model.BatteryStatus = Normalize(model.BatteryStatus);
            model.Note = Normalize(model.Note);

            HydrateTargetProduct(model, model.TargetProductId);
            model.EstimatedTradeInPrice = CalculateEstimatedPrice(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var request = new TradeInRequest
            {
                RequestCode = $"TC{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}",
                CustomerName = model.CustomerName,
                PhoneNumber = model.PhoneNumber,
                OldDeviceName = model.OldDeviceName,
                Brand = model.Brand,
                Storage = model.Storage,
                Condition = model.Condition,
                ScreenStatus = model.ScreenStatus,
                BatteryStatus = model.BatteryStatus,
                HasOriginalBox = model.HasOriginalBox,
                HasCharger = model.HasCharger,
                OriginalPurchasePrice = model.OriginalPurchasePrice,
                EstimatedTradeInPrice = model.EstimatedTradeInPrice,
                TargetProductId = model.TargetProductId,
                TargetProductName = model.TargetProductName,
                Note = model.Note,
                Status = "New",
                CreatedAt = DateTime.Now
            };

            _context.TradeInRequests.Add(request);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Đã gửi yêu cầu thu cũ lên đời. Mã phiếu: {request.RequestCode}.";
            return RedirectToAction("Result", new { id = request.Id });
        }

        [HttpGet]
        public IActionResult Result(int id)
        {
            var request = _context.TradeInRequests.AsNoTracking().FirstOrDefault(x => x.Id == id);
            if (request == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy phiếu thu cũ lên đời.";
                return RedirectToAction("Index", "Home");
            }

            return View(request);
        }

        private void HydrateTargetProduct(TradeInViewModel model, int? targetProductId)
        {
            if (!targetProductId.HasValue || targetProductId.Value <= 0)
            {
                return;
            }

            var product = _context.Products.AsNoTracking().FirstOrDefault(x => x.Id == targetProductId.Value);
            if (product == null)
            {
                model.TargetProductId = null;
                return;
            }

            model.TargetProductId = product.Id;
            model.TargetProductName = product.Name;
            model.TargetProductPrice = product.Price;
        }

        private static decimal CalculateEstimatedPrice(TradeInViewModel model)
        {
            var basePrice = model.OriginalPurchasePrice > 0
                ? model.OriginalPurchasePrice
                : Math.Max(model.TargetProductPrice * 0.45m, 3000000m);

            var factor = model.Condition switch
            {
                "Excellent" => 0.58m,
                "Good" => 0.45m,
                "Scratched" => 0.34m,
                "Broken" => 0.18m,
                _ => 0.35m
            };

            if (model.ScreenStatus == "Scratched")
            {
                factor -= 0.06m;
            }
            else if (model.ScreenStatus == "Broken")
            {
                factor -= 0.14m;
            }

            if (model.BatteryStatus == "Weak")
            {
                factor -= 0.05m;
            }

            if (model.HasOriginalBox)
            {
                factor += 0.02m;
            }

            if (model.HasCharger)
            {
                factor += 0.01m;
            }

            factor = Math.Clamp(factor, 0.1m, 0.65m);
            var estimated = basePrice * factor;
            return Math.Round(estimated / 1000m, 0) * 1000m;
        }

        private static string Normalize(string? value)
        {
            return value?.Trim() ?? string.Empty;
        }
    }
}
