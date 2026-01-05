using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RezervationMPA101.Contexts;
using RezervationMPA101.Models;
using RezervationMPA101.ViewModels.CityVM;

namespace RezervationMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AutoValidateAntiforgeryToken]
    public class CityController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {


            var citys = await _context.Cities.Select(city => new CityGetVM()
            {
                Id = city.Id,
                Name = city.Name,

            }).ToListAsync();
            return View(citys);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync(CityCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            City city = new()
            {
                Name = vm.Name,
            };
            await _context.Cities.AddAsync(city);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city is null) return NotFound();
            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Info(int id)
        {
            var city = await _context.Cities.Select(city => new CityGetVM()
            {
                Id = city.Id,
                Name = city.Name

            }).FirstOrDefaultAsync(x => x.Id == id);
            if (city is null) return NotFound();
            return View(city);

        }
    }
}
