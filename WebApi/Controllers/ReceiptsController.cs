using Business.Interfaces;
using Business.Models;
using Business.Validation;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReceiptsController : ControllerBase
{
    private readonly IReceiptService service;

    public ReceiptsController(IReceiptService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReceiptModel>>> GetAll()
    {
        var receipts = await this.service.GetAllAsync();

        return this.Ok(receipts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReceiptModel>> GetById(int id)
    {
        var receipt = await this.service.GetByIdAsync(id);

        if (receipt == null)
        {
            return this.NotFound();
        }

        return this.Ok(receipt);
    }

    [HttpPost]
    public async Task<ActionResult<ReceiptModel>> Create([FromBody] ReceiptModel model)
    {
        var createdReceipt = await this.service.AddAsync(model);
        return this.CreatedAtAction(nameof(this.GetById), new { id = createdReceipt.Id }, createdReceipt);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ReceiptModel model)
    {
        try
        {
            ReceiptValidation.Validate(model, model.Id);
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }

        if (id != model.Id)
        {
            return this.BadRequest("ID mismatch between route and body.");
        }

        await this.service.UpdateAsync(model);
        return this.NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await this.service.DeleteAsync(id);
        return this.NoContent();
    }

    [HttpPost("{receiptId}/products/{productId}")]
    public async Task<IActionResult> AddProduct(int receiptId, int productId, [FromQuery] int quantity)
    {
        try
        {
            await this.service.AddProductAsync(productId, receiptId, quantity);
            return this.Ok();
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    [HttpDelete("{receiptId}/products/{productId}")]
    public async Task<IActionResult> RemoveProduct(int receiptId, int productId, [FromQuery] int quantity)
    {
        try
        {
            await this.service.RemoveProductAsync(productId, receiptId, quantity);
            return this.Ok();
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    [HttpGet("{receiptId}/details")]
    public async Task<ActionResult<IEnumerable<ReceiptDetailModel>>> GetReceiptDetails(int receiptId)
    {
        try
        {
            var details = await this.service.GetReceiptDetailsAsync(receiptId);
            return this.Ok(details);
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    [HttpGet("{receiptId}/total")]
    public async Task<ActionResult<decimal>> GetReceiptTotal(int receiptId)
    {
        try
        {
            var total = await this.service.ToPayAsync(receiptId);
            return this.Ok(total);
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    [HttpPost("{receiptId}/checkout")]
    public async Task<IActionResult> CheckOut(int receiptId)
    {
        try
        {
            await this.service.CheckOutAsync(receiptId);
            return this.Ok();
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    [HttpGet("period")]
    public async Task<ActionResult<IEnumerable<ReceiptModel>>> GetReceiptsByPeriod([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            var receipts = await this.service.GetReceiptsByPeriodAsync(startDate, endDate);
            return this.Ok(receipts);
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }
    }
}
