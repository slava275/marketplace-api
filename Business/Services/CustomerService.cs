using AutoMapper;
using Business.Interfaces;
using Business.Models;
using Business.Validation;
using Data.Entities;
using Data.Interfaces;

namespace Business.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public CustomerService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<CustomerModel> AddAsync(CustomerModel model)
    {
        CustomerModelValidation.Validate(model);

        var customer = this.mapper.Map<Customer>(model);

        await this.unitOfWork.CustomerRepository.AddAsync(customer);
        await this.unitOfWork.SaveAsync();

        return this.mapper.Map<CustomerModel>(customer);
    }

    public async Task DeleteAsync(int modelId)
    {
        if (modelId <= 0)
        {
            throw new ArgumentException("Invalid customer ID.", nameof(modelId));
        }

        await this.unitOfWork.CustomerRepository.DeleteByIdAsync(modelId);
        await this.unitOfWork.SaveAsync();
    }

    public async Task<IEnumerable<CustomerModel>> GetAllAsync()
    {
        var customers = await this.unitOfWork.CustomerRepository.GetAllWithDetailsAsync();

        return this.mapper.Map<IEnumerable<CustomerModel>>(customers);
    }

    public async Task<CustomerModel> GetByIdAsync(int id)
    {
        var customer = await this.unitOfWork.CustomerRepository.GetByIdWithDetailsAsync(id);

        if (customer == null)
        {
            return new CustomerModel();
        }

        return this.mapper.Map<CustomerModel>(customer);
    }

    public async Task<IEnumerable<CustomerModel>> GetCustomersByProductIdAsync(int productId)
    {
        var customers = await this.unitOfWork.CustomerRepository.GetAllWithDetailsAsync();
        var filteredCustomers = customers
            .Where(c => c.Receipts.Any(r => r.ReceiptDetails.Any(rd => rd.ProductId == productId)));

        return this.mapper.Map<IEnumerable<CustomerModel>>(filteredCustomers);
    }

    public async Task UpdateAsync(CustomerModel model)
    {
        CustomerModelValidation.Validate(model);

        if (model.Id <= 0)
        {
            throw new ArgumentException("Invalid ID");
        }

        var customer = this.mapper.Map<Customer>(model);

        this.unitOfWork.CustomerRepository.Update(customer);
        await this.unitOfWork.SaveAsync();
    }
}
