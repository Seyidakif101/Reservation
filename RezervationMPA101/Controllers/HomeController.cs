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
        public IActionResult Index()
        {

            return View();
        }
        public async Task<IActionResult> Create(RezervationCreateVM vm)
        {

            if (!ModelState.IsValid)
            {
                await ViewsBagItem();
                return View();
            }
            var isExistingCity = await _context.Cities.AnyAsync(c => c.Id == vm.CityId);
            if (!isExistingCity)
            {
                ModelState.AddModelError("CityId", "Secdiyiniz City yoxdu!");
                return View(vm);
            }
            Rezervation rezervation = new()
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email
            };
            await _context.Rezes.AddAsync(rezervation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
          
        }
        private async Task ViewsBagItem()
        {
            var cities = await _context.Cities.ToListAsync();
            ViewBag.City = cities;
        }

    }
}
