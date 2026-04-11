using Assignment_1.Models;

namespace Assignment_1.Repositories
{
    public static class OrderRepository
    {
        private static List<ProductOrder> _orders = new List<ProductOrder>();
        private static int _nextId = 1;

        public static List<ProductOrder> GetAll() => _orders.ToList();

        public static List<ProductOrder> GetByCustomerId(int customerId) =>
            _orders.Where(o => o.CustomerId == customerId).ToList();

        public static void Add(ProductOrder order)
        {
            order.Id = _nextId++;
            order.OrderDate = DateTime.Now;
            _orders.Add(order);
        }
    }
}
