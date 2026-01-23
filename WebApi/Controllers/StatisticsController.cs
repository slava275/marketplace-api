using Business.Interfaces;
using Business.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticService service;
    public StatisticsController(IStatisticService service)
    {
        this.service = service;
    }

    [HttpGet("most-popular-products")]
    public async Task<ActionResult<IEnumerable<ProductModel>>> GetMostPopularProducts([FromQuery] int count)
    {
        if (count < 0)
        {
            return this.BadRequest("Count must be greater than zero.");
        }

        var products = await this.service.GetMostPopularProductsAsync(count);
        return this.Ok(products);
    }

    [HttpGet("customers-most-popular-products")]
    public async Task<ActionResult<IEnumerable<ProductModel>>> GetCustomersMostPopularProducts([FromQuery] int count, [FromQuery] int customerId)
    {
        if (count <= 0)
        {
            return this.BadRequest("Count must be greater than zero.");
        }
        if (customerId <= 0)
        {
            return this.BadRequest("CustomerId must be greater than zero.");
        }

        var products = await this.service.GetCustomersMostPopularProductsAsync(count, customerId);
        return this.Ok(products);
    }

    [HttpGet("most-valuable-customers")]
    public async Task<ActionResult<IEnumerable<CustomerModel>>> GetMostValuableCustomers([FromQuery] int count, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        if (count <= 0)
        {
            return this.BadRequest("Count must be greater than zero.");
        }
        if (startDate >= endDate)
        {
            return this.BadRequest("StartDate must be earlier than EndDate.");
        }

        var customers = await this.service.GetMostValuableCustomersAsync(count, startDate, endDate);
        return this.Ok(customers);
    }

    [HttpGet("income-of-category")]
    public async Task<ActionResult<decimal>> GetIncomeOfCategory([FromQuery] int categoryId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        if (categoryId <= 0)
        {
            return this.BadRequest("CategoryId must be greater than zero.");
        }
        if (startDate >= endDate)
        {
            return this.BadRequest("StartDate must be earlier than EndDate.");
        }

        var income = await this.service.GetIncomeOfCategoryInPeriod(categoryId, startDate, endDate);
        return this.Ok(income);
    }
}
