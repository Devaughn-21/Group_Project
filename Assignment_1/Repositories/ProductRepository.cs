using Assignment_1.Models;

namespace Assignment_1.Repositories
{
    public static class ProductRepository
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Oil Filter", Description = "High-performance synthetic oil filter fits most vehicles.", Price = 12.99m, Category = ProductCategory.Engine, StockQuantity = 50 },
            new Product { Id = 2, Name = "Brake Pads (Front)", Description = "Ceramic front brake pads for smooth, quiet stopping.", Price = 49.99m, Category = ProductCategory.Brakes, StockQuantity = 30 },
            new Product { Id = 3, Name = "All-Season Tire 205/55R16", Description = "Durable all-season tire with excellent wet traction.", Price = 129.99m, Category = ProductCategory.Tires, StockQuantity = 20 },
            new Product { Id = 4, Name = "Car Battery 12V", Description = "Reliable 12V battery with 3-year warranty.", Price = 89.99m, Category = ProductCategory.Electrical, StockQuantity = 15 },
            new Product { Id = 5, Name = "LED Headlight Bulbs", Description = "Bright LED replacement headlight bulb pair.", Price = 34.99m, Category = ProductCategory.Electrical, StockQuantity = 40 },
            new Product { Id = 6, Name = "Windshield Wiper Blades", Description = "Universal fit wiper blades, pair.", Price = 19.99m, Category = ProductCategory.Exterior, StockQuantity = 60 }
        };

        private static int _nextId = 7;

        public static List<Product> GetAll() => _products.ToList();

        public static List<Product> GetByCategory(ProductCategory category) =>
            _products.Where(p => p.Category == category).ToList();

        public static Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public static void Add(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
        }

        public static void Update(Product updated)
        {
            var existing = _products.FirstOrDefault(p => p.Id == updated.Id);
            if (existing != null)
            {
                existing.Name = updated.Name;
                existing.Description = updated.Description;
                existing.Price = updated.Price;
                existing.Category = updated.Category;
                existing.StockQuantity = updated.StockQuantity;
            }
        }

        public static void Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
                _products.Remove(product);
        }
    }
}
