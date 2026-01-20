using Data.Data;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class ReceiptRepository : IReceiptRepository
{
    private readonly TradeMarketDbContext context;

    public ReceiptRepository(TradeMarketDbContext context)
    {
        this.context = context;
    }

    public async Task AddAsync(Receipt entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to add cannot be null.");
        }

        await this.context.Receipts.AddAsync(entity);
    }

    public void Delete(Receipt entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to delete cannot be null.");
        }

        this.context.Receipts.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var receipt = await this.context.Receipts.FindAsync(id);

        if (receipt == null)
        {
            throw new ArgumentException($"No Receipt found with ID {id}.");
        }

        this.context.Receipts.Remove(receipt);
    }

    public async Task<IEnumerable<Receipt>> GetAllAsync()
    {
        return await this.context.Receipts.ToListAsync();
    }

    public async Task<IEnumerable<Receipt>> GetAllWithDetailsAsync()
    {
        return await this.context.Receipts
            .Include(r => r.ReceiptDetails)
                .ThenInclude(rd => rd.Product)
                    .ThenInclude(p => p.Category)
            .Include(r => r.Customer)
                .ThenInclude(c => c.Person)
            .ToListAsync();
    }

    public async Task<Receipt?> GetByIdAsync(int id)
    {
        return await this.context.Receipts.FindAsync(id);
    }

    public async Task<Receipt?> GetByIdWithDetailsAsync(int id)
    {
        return await this.context.Receipts
            .Include(r => r.ReceiptDetails)
                .ThenInclude(rd => rd.Product)
                    .ThenInclude(p => p.Category)
            .Include(r => r.Customer)
                .ThenInclude(c => c.Person)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public void Update(Receipt entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to update cannot be null.");
        }

        this.context.Receipts.Update(entity);
    }
}
