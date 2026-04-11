using Assignment_1.Models;

namespace Assignment_1.Repositories
{
    public static class ServiceRepository
    {
        private static List<Service> _services = new List<Service>
        {
            new Service { Id = 1, Name = "Oil Change", Description = "Full synthetic oil change with filter replacement.", Price = 59.99m, DurationHours = 0.5m, Category = ServiceCategory.Maintenance },
            new Service { Id = 2, Name = "Brake Inspection", Description = "Complete brake system inspection — pads, rotors, and calipers.", Price = 39.99m, DurationHours = 1.0m, Category = ServiceCategory.Inspection },
            new Service { Id = 3, Name = "Tire Rotation & Balance", Description = "Rotate all four tires and rebalance for even wear.", Price = 49.99m, DurationHours = 1.0m, Category = ServiceCategory.Maintenance },
            new Service { Id = 4, Name = "Engine Diagnostic", Description = "Computer diagnostic scan to identify fault codes.", Price = 79.99m, DurationHours = 1.5m, Category = ServiceCategory.Diagnostics },
            new Service { Id = 5, Name = "Full Detail & Wash", Description = "Interior vacuum, exterior wash, wax, and polish.", Price = 149.99m, DurationHours = 3.0m, Category = ServiceCategory.Detailing },
            new Service { Id = 6, Name = "Transmission Repair", Description = "Diagnose and repair transmission issues.", Price = 399.99m, DurationHours = 6.0m, Category = ServiceCategory.Repair }
        };

        private static int _nextId = 7;

        public static List<Service> GetAll() => _services.ToList();

        public static List<Service> GetByCategory(ServiceCategory category) =>
            _services.Where(s => s.Category == category).ToList();

        public static Service? GetById(int id) => _services.FirstOrDefault(s => s.Id == id);

        public static void Add(Service service)
        {
            service.Id = _nextId++;
            _services.Add(service);
        }

        public static void Update(Service updated)
        {
            var existing = _services.FirstOrDefault(s => s.Id == updated.Id);
            if (existing != null)
            {
                existing.Name = updated.Name;
                existing.Description = updated.Description;
                existing.Price = updated.Price;
                existing.DurationHours = updated.DurationHours;
                existing.Category = updated.Category;
            }
        }

        public static void Delete(int id)
        {
            var service = _services.FirstOrDefault(s => s.Id == id);
            if (service != null)
                _services.Remove(service);
        }
    }
}
