using Assignment_1.Models;

namespace Assignment_1.Repositories
{
    public static class OrderRepository
    {
        private static List<Order> _orders = new();

        private static int _nextId = 1;

        public static void AddOrder(Order order)
        {
            order.Id = _nextId++;
            _orders.Add(order);
        }

        public static List<Order> GetAllOrders()
        { return _orders; }
    }
}
