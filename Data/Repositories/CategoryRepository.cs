using Data.Data;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly TradeMarketDbContext context;

    public CategoryRepository(TradeMarketDbContext context)
    {
        this.context = context;
    }

    public async Task AddAsync(ProductCategory entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to add cannot be null.");
        }

        await this.context.ProductCategories.AddAsync(entity);
    }

    public void Delete(ProductCategory entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to delete cannot be null.");
        }

        this.context.ProductCategories.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var category = await this.context.ProductCategories.FindAsync(id);

        if (category == null)
        {
            throw new ArgumentException($"No ProductCategory found with ID {id}.");
        }

        this.context.ProductCategories.Remove(category);
    }

    public async Task<IEnumerable<ProductCategory>> GetAllAsync()
    {
        return await this.context.ProductCategories.ToListAsync();
    }

    public async Task<ProductCategory?> GetByIdAsync(int id)
    {
        return await this.context.ProductCategories.FindAsync(id);
    }

    public void Update(ProductCategory entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to update cannot be null.");
        }

        this.context.ProductCategories.Update(entity);
    }
}
