using Business.Interfaces;
using Business.Models;
using Business.Validation;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService service;

    public CustomersController(ICustomerService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerModel>>> GetAll()
    {
        var customers = await this.service.GetAllAsync();

        return this.Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerModel>> GetById(int id)
    {
        var customer = await this.service.GetByIdAsync(id);

        if (customer == null)
        {
            return this.NotFound();
        }

        return this.Ok(customer);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CustomerModel customerModel)
    {
        try
        {
            CustomerModelValidation.Validate(customerModel);
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }

        var createdCustomer = await this.service.AddAsync(customerModel);

        return this.CreatedAtAction(nameof(this.GetById), new { id = createdCustomer.Id }, createdCustomer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CustomerModel customerModel)
    {
        try
        {
            CustomerModelValidation.Validate(customerModel);
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }

        if (id != customerModel.Id)
        {
            return this.BadRequest("ID mismatch between route and body.");
        }
        await this.service.UpdateAsync(customerModel);

        return this.NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await this.service.DeleteAsync(id);
        return this.NoContent();
    }

    [HttpGet("by-product/{productId}")]
    public async Task<ActionResult<IEnumerable<CustomerModel>>> GetCustomersByProductId(int productId)
    {
        var customers = await this.service.GetCustomersByProductIdAsync(productId);
        return this.Ok(customers);
    }
}
