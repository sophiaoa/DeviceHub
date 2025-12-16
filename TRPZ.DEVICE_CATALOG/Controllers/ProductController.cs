using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TRPZ.DEVICE_CATALOG.Models;

namespace TRPZ.DEVICE_CATALOG.Controllers
{
    public class ProductController : Controller
    {
        private readonly DevicecatalogContext _context;

        // Конструктор отримує доступ до БД через Dependency Injection
        public ProductController(DevicecatalogContext context)
        {
            _context = context;
        }

        // GET: Product
        public async Task<IActionResult> Index(int? brandId, int? categoryId)
        {
            var productsQuery = _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .AsQueryable();

            // Фільтрація по бренду
            if (brandId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.BrandId == brandId);
            }

            // Фільтрація по категорії
            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
            }

            var viewModel = new CatalogViewModel
            {
                Products = await productsQuery.ToListAsync(),
                Brands = await _context.Brands.ToListAsync(),
                Categories = await _context.Categories.ToListAsync(),
                SelectedBrandId = brandId,
                SelectedCategoryId = categoryId
            };

            return View(viewModel);
        }

        // GET: Product/Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                // Підтягуємо характеристики
                .Include(p => p.ValueAttributes)
                    .ThenInclude(va => va.Attribute)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Product/Create
        public IActionResult Create()
        {
            ViewData["BrandId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Brands, "Id", "Name");
            ViewData["CategoryId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "Id", "Name");

            // Передаємо список всіх можливих характеристик
            ViewBag.AllAttributes = _context.Attributes.ToList();

            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Price,Description,Image,CategoryId,BrandId")] Product product, Dictionary<int, string> attrValues)
        {
            ModelState.Remove("Brand");
            ModelState.Remove("Category");
            ModelState.Remove("ValueAttributes");

            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();

                if (attrValues != null)
                {
                    foreach (var item in attrValues)
                    {
                        // Якщо поле не пусте - записуємо в базу
                        if (!string.IsNullOrWhiteSpace(item.Value))
                        {
                            var valueAttribute = new ValueAttribute
                            {
                                ProductId = product.Id,
                                AttributeId = item.Key, 
                                Value = item.Value      
                            };
                            _context.ValueAttributes.Add(valueAttribute);
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            // Якщо помилка - відновлюємо списки
            ViewData["BrandId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Brands, "Id", "Name", product.BrandId);
            ViewData["CategoryId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            ViewBag.AllAttributes = _context.Attributes.ToList(); 
            return View(product);
        }

        // GET: Product/Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Product/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Product/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Заповнюємо випадаючі списки поточними значеннями товару
            ViewData["BrandId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Brands, "Id", "Name", product.BrandId);
            ViewData["CategoryId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // POST: Product/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,Description,Image,CategoryId,BrandId")] Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Brand");
            ModelState.Remove("Category");
            ModelState.Remove("ValueAttributes");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Products.Any(e => e.Id == product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["BrandId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Brands, "Id", "Name", product.BrandId);
            ViewData["CategoryId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }
    }
}