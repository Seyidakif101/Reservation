using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RezervationMPA101.Contexts;
using RezervationMPA101.Models;
using RezervationMPA101.ViewModels.CityVM;
using RezervationMPA101.ViewModels.CouponVM;

namespace RezervationMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AutoValidateAntiforgeryToken]
    public class CouponController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {


            var coupons = await _context.Coupons.Select(coupon => new CouponGetVM()
            {
                Id = coupon.Id,
                CreateDate=coupon.CreatedDate,
                ExpireDate=coupon.ExpireDate,
                CouponTitle=coupon.CouponTitle

            }).ToListAsync();
            return View(coupons);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CouponCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            Coupon coupon = new()
            {
                ExpireDate = vm.ExpireDate,
                CouponTitle = vm.CouponTitle
            };
            coupon.CreatedDate = DateTime.UtcNow.AddHours(4);
            await _context.Coupons.AddAsync(coupon);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);
            if (coupon is null) return NotFound();
            _context.Coupons.Remove(coupon);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Info(int id)
        {
            var coupon = await _context.Coupons.Select(coupon => new CouponGetVM()
            {
                Id = coupon.Id,
                CreateDate = coupon.CreatedDate,
                ExpireDate = coupon.ExpireDate,
                CouponTitle = coupon.CouponTitle

            }).FirstOrDefaultAsync(x => x.Id == id);
            if (coupon is null) return NotFound();
            return View(coupon);

        }
    }
}
