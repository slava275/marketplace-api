using Data.Data;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly TradeMarketDbContext context;

    public CustomerRepository(TradeMarketDbContext context)
    {
        this.context = context;
    }

    public async Task AddAsync(Customer entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to add cannot be null.");
        }

        await this.context.Customers.AddAsync(entity);
    }

    public void Delete(Customer entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to delete cannot be null.");
        }

        this.context.Customers.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var customer = await this.context.Customers.FindAsync(id);

        if (customer == null)
        {
            throw new ArgumentException($"Customer with ID {id} not found.");
        }

        this.context.Customers.Remove(customer);
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        return await this.context.Customers.ToListAsync();
    }

    public async Task<IEnumerable<Customer>> GetAllWithDetailsAsync()
    {
        return await this.context.Customers
            .Include(c => c.Person)
            .Include(c => c.Receipts)
                .ThenInclude(r => r.ReceiptDetails)
            .ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await this.context.Customers.FindAsync(id);
    }

    public async Task<Customer?> GetByIdWithDetailsAsync(int id)
    {
        return await this.context.Customers
            .Include(c => c.Person)
            .Include(c => c.Receipts)
                .ThenInclude(r => r.ReceiptDetails)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public void Update(Customer entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to update cannot be null.");
        }

        this.context.Customers.Update(entity);
    }
}
