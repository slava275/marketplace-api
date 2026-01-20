using Data.Data;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class ReceiptDetailRepository : IReceiptDetailRepository
{
    private readonly TradeMarketDbContext context;

    public ReceiptDetailRepository(TradeMarketDbContext context)
    {
        this.context = context;
    }

    public async Task AddAsync(ReceiptDetail entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to add cannot be null.");
        }

        this.context.Add(entity);
    }

    public void Delete(ReceiptDetail entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to delete cannot be null.");
        }

        this.context.ReceiptDetails.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var receiptDetail = await this.context.ReceiptDetails.FirstOrDefaultAsync(x => x.Id == id);

        if (receiptDetail == null)
        {
            throw new ArgumentException("The entity to delete cannot be null.");
        }

        this.context.ReceiptDetails.Remove(receiptDetail);
    }

    public async Task<IEnumerable<ReceiptDetail>> GetAllAsync()
    {
        return await this.context.ReceiptDetails.ToListAsync();
    }

    public async Task<IEnumerable<ReceiptDetail>> GetAllWithDetailsAsync()
    {
        return await this.context.ReceiptDetails
            .Include(rd => rd.Product)
                .ThenInclude(p => p.Category)
            .Include(rd => rd.Receipt)
            .ToListAsync();
    }

    public async Task<ReceiptDetail?> GetByIdAsync(int id)
    {
        return await this.context.ReceiptDetails.FindAsync(id);
    }

    public void Update(ReceiptDetail entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to update cannot be null.");
        }

        this.context.ReceiptDetails.Update(entity);
    }
}
