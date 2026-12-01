using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService;
using RepairIT.CustomersService;
using RepairIT.Shared;

namespace RepairIT.Tests;

public class CustomerServiceTest
{
    private RepairITDbContext CreateContext()
    {
        var options =
            new DbContextOptionsBuilder<RepairITDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new RepairITDbContext(options);
    }

    [Fact]
    public void CreateCustomer_ReturnsNewCustomer()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        CustomerService service = new CustomerService(context);

        // Act
        Customer newCustomer = service.CreateCustomer("Jane", "Doe", "06 67 67 67 67", "Townsville");

        // Assert
        Assert.NotNull(newCustomer);
        Assert.Contains(context.Customers, c => c.Id == newCustomer.Id); // checks that the new computer is added in the database context
    }

    [Fact]
    public void UpdatingCustomer_UpdatesOnlySpecifiedFiels()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        CustomerService service = new CustomerService(context);

        // Act
        Customer customer = service.CreateCustomer("Jane", "Doe", "06 67 67 67 67", "Townsville");
        service.UpdateCustomer(customer.Id, "John", null, null, null);

        // Assert
        Assert.NotNull(customer);
        Assert.Equal("John", customer.FirstName);
        Assert.Equal("Doe", customer.LastName);
        Assert.Equal("06 67 67 67 67", customer.PhoneNumber);
        Assert.Equal("Townsville", customer.Address);
    }
}
