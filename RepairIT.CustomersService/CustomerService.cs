using RepairIT.CatalogService;
using RepairIT.Shared;

namespace RepairIT.CustomersService;

public class CustomerService : ICustomerService
{
    private readonly RepairITDbContext _context;

    public CustomerService(RepairITDbContext context)
    {
        _context = context;
    }

    public Customer CreateCustomer(string firstName, string lastName, string phoneNumber, string address)
    {
        Customer newCustomer = new Customer { FirstName = firstName, LastName = lastName, PhoneNumber = phoneNumber, Address = address };
        _context.Customers.Add(newCustomer);
        _context.SaveChanges();
        return newCustomer;
    }
    public Customer? UpdateCustomer(int id, string? firstName, string? lastName, string? phoneNumber, string? address)
    {
        Customer? customer = _context.Customers.Find(id);

        if (customer != null)
        {
            customer.FirstName = firstName ?? customer.FirstName;
            customer.LastName = lastName ?? customer.LastName;
            customer.PhoneNumber = phoneNumber ?? customer.PhoneNumber;
            customer.Address = address ?? customer.Address;
            _context.SaveChanges();
        }

        return customer;
    }
    public List<Customer> ListCustomers()
    {
        return _context.Customers.ToList();
    }

}
