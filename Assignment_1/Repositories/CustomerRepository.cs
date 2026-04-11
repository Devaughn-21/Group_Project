using Assignment_1.Models;

namespace Assignment_1.Repositories
{
    public static class CustomerRepository
    {
        private static readonly List<Customer> _customers = new List<Customer>
        {
            new Customer { Id = 1, Username = "john", Password = "password1", FullName = "John Smith" },
            new Customer { Id = 2, Username = "jane", Password = "password2", FullName = "Jane Doe" },
            new Customer { Id = 3, Username = "dev", Password = "password3", FullName = "Devaughn Channer" }
        };

        public static Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);

        public static Customer? Authenticate(string username, string password) =>
            _customers.FirstOrDefault(c =>
                c.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                c.Password == password);
    }
}
