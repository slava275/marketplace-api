using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Data;

public class TradeMarketDbContext : DbContext
{
    public TradeMarketDbContext(DbContextOptions<TradeMarketDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => this.Set<Customer>();

    public DbSet<Person> Persons => this.Set<Person>();

    public DbSet<Product> Products => this.Set<Product>();

    public DbSet<ProductCategory> ProductCategories => this.Set<ProductCategory>();

    public DbSet<Receipt> Receipts => this.Set<Receipt>();

    public DbSet<ReceiptDetail> ReceiptsDetails => this.Set<ReceiptDetail>();
}
