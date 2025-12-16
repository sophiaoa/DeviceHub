using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TRPZ.DEVICE_CATALOG.Models;

namespace TRPZ.DEVICE_CATALOG.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AttributeController : Controller
    {
        private readonly DevicecatalogContext _context;

        public AttributeController(DevicecatalogContext context)
        {
            _context = context;
        }

        // Список характеристик
        public async Task<IActionResult> Index()
        {
            return View(await _context.Attributes.ToListAsync());
        }

        // Створення нової (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Створення нової (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] TRPZ.DEVICE_CATALOG.Models.Attribute attribute)
        {
            if (ModelState.IsValid)
            {
                _context.Add(attribute);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(attribute);
        }

        // GET: Attribute/Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var attribute = await _context.Attributes.FirstOrDefaultAsync(m => m.Id == id);
            if (attribute == null) return NotFound();

            return View(attribute);
        }

        // POST: Attribute/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var attribute = await _context.Attributes.FindAsync(id);
            if (attribute != null)
            {
                _context.Attributes.Remove(attribute);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}