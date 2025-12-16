using TRPZ.DEVICE_CATALOG.Models;

namespace TRPZ.DEVICE_CATALOG.Models
{
    public class CatalogViewModel
    {
        // Список товарів, які ми показуємо
        public IEnumerable<Product> Products { get; set; }

        // Списки для меню фільтрів
        public IEnumerable<Brand> Brands { get; set; }
        public IEnumerable<Category> Categories { get; set; }

        // Підсвітка в меню
        public int? SelectedBrandId { get; set; }
        public int? SelectedCategoryId { get; set; }
    }
}