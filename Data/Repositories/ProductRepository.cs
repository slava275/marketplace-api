using Data.Data;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly TradeMarketDbContext context;

    public ProductRepository(TradeMarketDbContext context)
    {
        this.context = context;
    }

    public async Task AddAsync(Product entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to add cannot be null.");
        }

        await this.context.Products.AddAsync(entity);
    }

    public void Delete(Product entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to delete cannot be null.");
        }

        this.context.Products.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var product = await this.context.Products.FindAsync(id);

        if (product == null)
        {
            throw new ArgumentException($"No Product found with ID {id}.");
        }

        this.context.Products.Remove(product);
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await this.context.Products.ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetAllWithDetailsAsync()
    {
        return await this.context.Products
            .Include(p => p.Category)
            .Include(p => p.ReceiptDetails)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await this.context.Products.FindAsync(id);
    }

    public async Task<Product?> GetByIdWithDetailsAsync(int id)
    {
        return await this.context.Products
            .Include(p => p.Category)
            .Include(p => p.ReceiptDetails)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public void Update(Product entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to update cannot be null.");
        }

        this.context.Products.Update(entity);
    }
}
