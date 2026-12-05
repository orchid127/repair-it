using RepairIT.Shared;

namespace RepairIT.CustomersService;

public interface ICustomerService
{
    public Customer CreateCustomer(string firstName, string lastName, string phoneNumber, string address);
    public Customer? UpdateCustomer(int id, string? firstName, string? lastName, string? phoneNumber, string? address);
    public List<Customer> ListCustomers();

}