using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorpageDemo.Models;
using RazorpageDemo.Services;

namespace RazorpageDemo.Pages
{
    public class CustomersModel : PageModel
    {
        private readonly CustomerService _service;

        public List<Customer> Customers { get; set; } = new();
        public Customer? SelectedCustomer { get; set; }

        public CustomersModel(CustomerService service)
        {
            _service = service;
        }

        // Optional id
        public void OnGet(int? id)
        {
            if (id.HasValue)
            {
                SelectedCustomer = _service.GetAll().FirstOrDefault(c => c.Id == id.Value);
            }
            else
            {
                Customers = _service.GetAll();
            }
        }
    }
}
