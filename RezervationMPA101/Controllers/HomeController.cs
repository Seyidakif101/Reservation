using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RezervationMPA101.Contexts;
using RezervationMPA101.Models;
using RezervationMPA101.ViewModels.RezervationVm;

namespace RezervationMPA101.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Create()
        {
            await LoadCities();
            return View();
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Create(RezervationCreateVM vm)
        {
            await LoadCities();

            if (!ModelState.IsValid)
                return View(vm);

            var cityExists = await _context.Cities.AnyAsync(c => c.Id == vm.CityId);
            if (!cityExists)
            {
                ModelState.AddModelError("CityId", "Seçil?n ??h?r mövcud deyil");
                return View(vm);
            }

            Coupon? coupon = null;

            if (!string.IsNullOrWhiteSpace(vm.CouponName))
            {
                coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.CouponTitle == vm.CouponName);

                if (coupon == null)
                {
                    ModelState.AddModelError("CouponName", "Kupon tap?lmad?");
                    return View(vm);
                }
            }

            Rezervation rezervation = new Rezervation
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,

                CityId = vm.CityId,

                CouponId = coupon?.Id ?? 0, 
                isBoarding = vm.isBoarding,
                isFooding = vm.isFooding,
                isSightseeing = vm.isSightseeing,
                isTermsAccepted = vm.isTermsAccepted ?? false
            };

            await _context.Rezes.AddAsync(rezervation);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Success));
        }

        public IActionResult Success()
        {
            return View();
        }

        private async Task LoadCities()
        {
            ViewBag.City = await _context.Cities.ToListAsync();
        }
    }

}
