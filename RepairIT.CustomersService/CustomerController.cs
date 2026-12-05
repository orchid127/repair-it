using Microsoft.AspNetCore.Mvc;
using RepairIT.Shared;

namespace RepairIT.CustomersService;

[ApiController]
[Route("api/customers")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly ILogger<CustomerController> _logger;

    public CustomerController(ICustomerService customerService, ILogger<CustomerController> logger)
    {
        _customerService = customerService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAllCustomers()
    {
        List<Customer> customers = _customerService.ListCustomers();

        _logger.LogInformation("------------------- ⋆⭒˚.⋆ list of customers ⋆⭒˚.⋆ -------------------");
        foreach (Customer c in customers)
        {
            _logger.LogInformation($"[customer #{c.Id}] first name : {c.FirstName} | last name : {c.LastName} | phone : {c.PhoneNumber} | address : {c.Address}");
        }
        _logger.LogInformation("--------------- ⋆⭒˚.⋆ end of list of customers ⋆⭒˚.⋆ ---------------\n");

        return Ok(customers);
    }

    [HttpPost]
    public IActionResult AddNewCustomer(string firstName, string lastName, string phoneNumber, string address)
    {
        Customer newCustomer = _customerService.CreateCustomer(firstName, lastName, phoneNumber, address);

        _logger.LogInformation($"------------------- ⋆⭒˚.⋆ customer #{newCustomer.Id} has been added ! ⋆⭒˚.⋆ -------------------");
        _logger.LogInformation($"[customer #{newCustomer.Id}] first name : {newCustomer} | last name : {newCustomer.LastName} | phone : {newCustomer.PhoneNumber} | address : {newCustomer.Address}");

        var location = Url.Action(nameof(AddNewCustomer), new { id = newCustomer.Id }) ?? $"/{newCustomer.Id}"; // URL where we can find the newly created Customer object
        return Created(location, newCustomer);
    }

    [HttpPut("{id}")]
    public IActionResult ModifyComputer(int id, string? firstName, string? lastName, string? phoneNumber, string? address)
    {
        Customer? existingCustomer = _customerService.UpdateCustomer(id, firstName, lastName, phoneNumber, address);

        if (existingCustomer == null)
        {
            return NotFound();
        }

        _logger.LogInformation($"------------------- ⋆⭒˚.⋆ customer #{existingCustomer.Id} has been updated ! ⋆⭒˚.⋆ -------------------");
        _logger.LogInformation($"[customer #{existingCustomer.Id}] first name : {existingCustomer} | last name : {existingCustomer.LastName} | phone : {existingCustomer.PhoneNumber} | address : {existingCustomer.Address}");

        return NoContent();
    }
}