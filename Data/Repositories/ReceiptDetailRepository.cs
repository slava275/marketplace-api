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

        await this.context.AddAsync(entity);
    }

    public void Delete(ReceiptDetail entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to delete cannot be null.");
        }

        this.context.ReceiptsDetails.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var receiptDetail = await this.context.ReceiptsDetails.FirstOrDefaultAsync(x => x.Id == id);

        if (receiptDetail == null)
        {
            throw new ArgumentException("The entity to delete cannot be null.");
        }

        this.context.ReceiptsDetails.Remove(receiptDetail);
    }

    public async Task<IEnumerable<ReceiptDetail>> GetAllAsync()
    {
        return await this.context.ReceiptsDetails.ToListAsync();
    }

    public async Task<IEnumerable<ReceiptDetail>> GetAllWithDetailsAsync()
    {
        return await this.context.ReceiptsDetails
            .Include(rd => rd.Product)
                .ThenInclude(p => p.Category)
            .Include(rd => rd.Receipt)
            .ToListAsync();
    }

    public async Task<ReceiptDetail?> GetByIdAsync(int id)
    {
        return await this.context.ReceiptsDetails.FindAsync(id);
    }

    public void Update(ReceiptDetail entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to update cannot be null.");
        }

        this.context.ReceiptsDetails.Update(entity);
    }
}
