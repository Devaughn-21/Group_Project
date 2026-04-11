using Assignment_1.Models;

namespace Assignment_1.Repositories
{
    public static class BookingRepository
    {
        private static List<ServiceBooking> _bookings = new List<ServiceBooking>();
        private static int _nextId = 1;

        public static List<ServiceBooking> GetAll() => _bookings.ToList();

        public static List<ServiceBooking> GetByCustomerId(int customerId) =>
            _bookings.Where(b => b.CustomerId == customerId).ToList();

        public static void Add(ServiceBooking booking)
        {
            booking.Id = _nextId++;
            _bookings.Add(booking);
        }
    }
}
