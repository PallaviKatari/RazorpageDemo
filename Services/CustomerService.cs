using RazorpageDemo.Models;

namespace RazorpageDemo.Services
{
    public class CustomerService
    {
        private readonly List<Customer> _customers = new()
        {
            new Customer { Id = 1, Name = "Alice", Email = "alice@example.com" },
            new Customer { Id = 2, Name = "Bob", Email = "bob@example.com" },
            new Customer { Id = 3, Name = "Charlie", Email = "charlie@example.com" },
            new Customer { Id = 4, Name = "Alice1", Email = "alice1@example.com" },
            new Customer { Id = 5, Name = "Bob1", Email = "bob1@example.com" },
            new Customer { Id = 6, Name = "Charlie1", Email = "charlie1@example.com" }
        };

        public List<Customer> GetAll() => _customers;
    }
}
