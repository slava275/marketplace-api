using Business.Interfaces;
using Business.Models;
using Business.Validation;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService service;
    public ProductsController(IProductService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductModel>>> GetAll()
    {
        var products = await this.service.GetAllAsync();
        return this.Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductModel>> GetById(int id)
    {
        var product = await this.service.GetByIdAsync(id);
        if (product == null)
        {
            return this.NotFound();
        }
        return this.Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductModel productModel)
    {
        try
        {
            ProductModelValidation.Validate(productModel);
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }

        var createdProduct = await this.service.AddAsync(productModel);
        return this.CreatedAtAction(nameof(this.GetById), new { id = createdProduct.Id }, createdProduct);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductModel productModel)
    {
        try
        {
            ProductModelValidation.Validate(productModel);
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }

        if (id != productModel.Id)
        {
            return this.BadRequest("ID mismatch between route and body.");
        }

        await this.service.UpdateAsync(productModel);
        return this.NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await this.service.DeleteAsync(id);
        return this.NoContent();
    }

    [HttpPost("filter")]
    public async Task<ActionResult<IEnumerable<ProductModel>>> GetProductsByFilter([FromBody] FilterSearchModel filter)
    {
        var products = await this.service.GetByFilterAsync(filter);

        return this.Ok(products);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<CategoryModel>>> GetAllCategories()
    {
        var categories = await this.service.GetAllProductCategoriesAsync();

        return this.Ok(categories);
    }

    [HttpPost("categories")]
    public async Task<IActionResult> AddCategory([FromBody] CategoryModel categoryModel)
    {
        try
        {
            CategoryModelValidation.Validate(categoryModel);
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }

        await this.service.AddCategoryAsync(categoryModel);
        return this.CreatedAtAction(nameof(GetById), new { id = categoryModel.Id }, categoryModel);
    }

    [HttpPut("categories/{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryModel categoryModel)
    {
        try
        {
            CategoryModelValidation.Validate(categoryModel);
        }
        catch (MarketException ex)
        {
            return this.BadRequest(ex.Message);
        }

        if (id != categoryModel.Id)
        {
            return this.BadRequest("ID mismatch between route and body.");
        }

        await this.service.UpdateCategoryAsync(categoryModel);
        return this.NoContent();
    }

    [HttpDelete("categories/{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        await this.service.RemoveCategoryAsync(id);
        return this.NoContent();
    }
}
