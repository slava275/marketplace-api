using AutoMapper;
using Business.Interfaces;
using Business.Models;
using Data.Interfaces;

namespace Business.Services;

public class StatisticService : IStatisticService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public StatisticService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<ProductModel>> GetCustomersMostPopularProductsAsync(int productCount, int customerId)
    {
        var receipts = await this.unitOfWork.ReceiptRepository.GetAllWithDetailsAsync();

        var popularProducts = receipts
        .Where(r => r.CustomerId == customerId)
        .SelectMany(r => r.ReceiptDetails)
        .GroupBy(rd => rd.ProductId)
        .Select(g => new
        {
            Product = g.First().Product,
            TotalQuantity = g.Sum(x => x.Quantity),
        })
        .OrderByDescending(x => x.TotalQuantity)
        .Take(productCount)
        .Select(x => x.Product);

        return this.mapper.Map<IEnumerable<ProductModel>>(popularProducts);
    }

    public async Task<decimal> GetIncomeOfCategoryInPeriod(int categoryId, DateTime startDate, DateTime endDate)
    {
        var receipts = await this.unitOfWork.ReceiptRepository.GetAllWithDetailsAsync();

        var filteredReceipts = receipts
            .Where(x => x.OperationDate >= startDate && x.OperationDate <= endDate);

        var income = filteredReceipts
            .SelectMany(r => r.ReceiptDetails)
            .Where(rd => rd.Product != null && rd.Product.ProductCategoryId == categoryId)
            .Sum(rd => rd.DiscountUnitPrice * rd.Quantity);

        return income;
    }

    public async Task<IEnumerable<ProductModel>> GetMostPopularProductsAsync(int productCount)
    {
        var details = await this.unitOfWork.ReceiptDetailRepository.GetAllWithDetailsAsync();

        var popularProducts = details
            .GroupBy(rd => rd.ProductId)
            .Select(g => new
            {
                Product = g.First().Product,
                TotalQuantity = g.Sum(x => x.Quantity),
            })
            .OrderByDescending(x => x.TotalQuantity)
            .Take(productCount)
            .Select(x => x.Product)
            .ToList();

        return this.mapper.Map<IEnumerable<ProductModel>>(popularProducts);
    }

    public async Task<IEnumerable<CustomerActivityModel>> GetMostValuableCustomersAsync(int customerCount, DateTime startDate, DateTime endDate)
    {
        var details = await this.unitOfWork.ReceiptRepository.GetAllWithDetailsAsync();

        var valuableCustomers = details
            .Where(r => r.OperationDate >= startDate && r.OperationDate <= endDate)
            .GroupBy(r => r.CustomerId)
            .Select(g => new CustomerActivityModel
            {
                CustomerId = g.Key,
                CustomerName = $"{g.First().Customer.Person.Name} {g.First().Customer.Person.Surname}",
                ReceiptSum = g.Sum(r => r.ReceiptDetails.Sum(rd => rd.DiscountUnitPrice * rd.Quantity)),
            })
            .OrderByDescending(x => x.ReceiptSum)
            .Take(customerCount)
            .ToList();

        return valuableCustomers;
    }
}
