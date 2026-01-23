using AutoMapper;
using Business.Interfaces;
using Business.Models;
using Business.Validation;
using Data.Data;
using Data.Entities;
using Data.Interfaces;

namespace Business.Services;

public class ReceiptService : IReceiptService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public ReceiptService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<ReceiptModel> AddAsync(ReceiptModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        var receipt = this.mapper.Map<Receipt>(model);

        await this.unitOfWork.ReceiptRepository.AddAsync(receipt);
        await this.unitOfWork.SaveAsync();
        return this.mapper.Map<ReceiptModel>(receipt);
    }

    public async Task AddProductAsync(int productId, int receiptId, int quantity)
    {
        if (productId <= 0 || receiptId <= 0 || quantity <= 0)
        {
            throw new MarketException("Product ID, Receipt ID, and Quantity must be greater than zero.");
        }

        var receipt = await this.unitOfWork.ReceiptRepository.GetByIdWithDetailsAsync(receiptId);

        if (receipt == null)
        {
            throw new MarketException($"Receipt with ID {receiptId} not found.");
        }

        receipt.ReceiptDetails ??= new List<ReceiptDetail>();
        var existingDetail = receipt.ReceiptDetails.FirstOrDefault(rd => rd.ProductId == productId);

        if (existingDetail != null)
        {
            existingDetail.Quantity += quantity;

            this.unitOfWork.ReceiptDetailRepository.Update(existingDetail);
        }
        else
        {
            var product = await this.unitOfWork.ProductRepository.GetByIdAsync(productId);

            if (product == null)
            {
                throw new MarketException($"Product with ID {productId} not found.");
            }

            if (receipt.Customer == null)
            {
                throw new MarketException("Customer not found");
            }

            decimal discount = receipt.Customer?.DiscountValue ?? 0;

            var newDetail = new ReceiptDetail
            {
                ReceiptId = receiptId,
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = product.Price,
                DiscountUnitPrice = product.Price * (1 - (discount / 100m)),
            };

            await this.unitOfWork.ReceiptDetailRepository.AddAsync(newDetail);
            receipt.ReceiptDetails.Add(newDetail);
        }

        this.unitOfWork.ReceiptRepository.Update(receipt);
        await this.unitOfWork.SaveAsync();
    }

    public async Task CheckOutAsync(int receiptId)
    {
        if (receiptId <= 0)
        {
            throw new ArgumentException("Receipt ID must be greater than zero.", nameof(receiptId));
        }

        var receipt = await this.unitOfWork.ReceiptRepository.GetByIdAsync(receiptId);

        if (receipt == null)
        {
            throw new InvalidOperationException($"Receipt with ID {receiptId} not found.");
        }

        receipt.IsCheckedOut = true;
        this.unitOfWork.ReceiptRepository.Update(receipt);
        await this.unitOfWork.SaveAsync();
    }

    public async Task DeleteAsync(int modelId)
    {
        if (modelId <= 0)
        {
            throw new ArgumentException("Model ID must be greater than zero.", nameof(modelId));
        }

        var receipt = await this.unitOfWork.ReceiptRepository.GetByIdWithDetailsAsync(modelId);

        if (receipt != null && receipt.ReceiptDetails != null)
        {
            var receiptDetails = receipt.ReceiptDetails.ToList();
            foreach (var detail in receiptDetails)
            {
                this.unitOfWork.ReceiptDetailRepository.Delete(detail);
            }
        }

        await this.unitOfWork.ReceiptRepository.DeleteByIdAsync(modelId);
        await this.unitOfWork.SaveAsync();
    }

    public async Task<IEnumerable<ReceiptModel>> GetAllAsync()
    {
        var receipts = await this.unitOfWork.ReceiptRepository.GetAllWithDetailsAsync();

        return this.mapper.Map<IEnumerable<ReceiptModel>>(receipts);
    }

    public async Task<ReceiptModel?> GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("ID must be greater than zero.", nameof(id));
        }

        var receipt = await this.unitOfWork.ReceiptRepository.GetByIdWithDetailsAsync(id);
        return this.mapper.Map<ReceiptModel>(receipt);
    }

    public async Task<IEnumerable<ReceiptDetailModel>> GetReceiptDetailsAsync(int receiptId)
    {
        var receipt = await this.unitOfWork.ReceiptRepository.GetByIdWithDetailsAsync(receiptId);
        if (receipt == null)
        {
            throw new InvalidOperationException($"Receipt with ID {receiptId} not found.");
        }

        var receiptDetails = receipt.ReceiptDetails;
        return this.mapper.Map<IEnumerable<ReceiptDetailModel>>(receiptDetails);
    }

    public async Task<IEnumerable<ReceiptModel>> GetReceiptsByPeriodAsync(DateTime startDate, DateTime endDate)
    {
        var receipts = await this.unitOfWork.ReceiptRepository.GetAllWithDetailsAsync();
        var filteredReceipts = receipts.Where(x => x.OperationDate > startDate && x.OperationDate < endDate);

        return this.mapper.Map<IEnumerable<ReceiptModel>>(filteredReceipts);
    }

    public async Task RemoveProductAsync(int productId, int receiptId, int quantity)
    {
        if (productId <= 0)
        {
            throw new ArgumentException("Product ID must be greater than zero.", nameof(productId));
        }

        if (receiptId <= 0)
        {
            throw new ArgumentException("Receipt ID must be greater than zero.", nameof(receiptId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
        }

        var receipt = await this.unitOfWork.ReceiptRepository.GetByIdWithDetailsAsync(receiptId);

        if (receipt == null)
        {
            throw new InvalidCastException($"Receipt with ID {receiptId} not found.");
        }

        var receiptModel = this.mapper.Map<ReceiptModel>(receipt);
        ReceiptValidation.Validate(receiptModel, receiptId);

        var receiptDetail = receipt!.ReceiptDetails?.FirstOrDefault(rd => rd.ProductId == productId);

        if (receiptDetail == null)
        {
            return;
        }

        if (quantity > receiptDetail.Quantity)
        {
            throw new MarketException($"Quantity to remove ({quantity}) exceeds available quantity ({receiptDetail.Quantity}) in receipt ID {receiptId}.");
        }

        receiptDetail.Quantity -= quantity;

        if (receiptDetail.Quantity <= 0)
        {
            this.unitOfWork.ReceiptDetailRepository.Delete(receiptDetail);
        }

        this.unitOfWork.ReceiptRepository.Update(receipt);
        await this.unitOfWork.SaveAsync();
    }

    public async Task<decimal> ToPayAsync(int receiptId)
    {
        var receipt = await this.unitOfWork.ReceiptRepository.GetByIdWithDetailsAsync(receiptId);
        if (receipt == null)
        {
            throw new InvalidOperationException($"Receipt with ID {receiptId} not found.");
        }

        var receiptDetails = receipt.ReceiptDetails;
        decimal sum = receiptDetails.Sum(x => x.Quantity * x.DiscountUnitPrice);

        return sum;
    }

    public async Task UpdateAsync(ReceiptModel model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model), "Model cannot be null.");
        }

        var receipt = this.mapper.Map<Receipt>(model);

        this.unitOfWork.ReceiptRepository.Update(receipt);
        await this.unitOfWork.SaveAsync();
    }
}
