using AutoMapper;
using Business.Models;
using Data.Entities;

namespace Business;

public class AutomapperProfile : Profile
{
    public AutomapperProfile()
    {
        this.CreateMap<Customer, CustomerModel>()
            .ForMember(cm => cm.Id, opt => opt.MapFrom(x => x.Id))
            .ForMember(cm => cm.Name, opt => opt.MapFrom(x => x.Person.Name))
            .ForMember(cm => cm.Surname, opt => opt.MapFrom(x => x.Person.Surname))
            .ForMember(cm => cm.BirthDate, opt => opt.MapFrom(x => x.Person.BirthDate))
            .ForMember(cm => cm.ReceiptsIds, opt => opt.MapFrom(x => x.Receipts.Select(r => r.Id)));

        this.CreateMap<CustomerModel, Customer>()
            .ForMember(c => c.PersonId, opt => opt.MapFrom(model => model.Id))
            .ForMember(c => c.Id, opt => opt.MapFrom(model => model.Id))
            .ForMember(c => c.Person, opt => opt.MapFrom(model => new Person
            {
                Id = model.Id,
                Name = model.Name,
                Surname = model.Surname,
                BirthDate = model.BirthDate,
            }))
            .ForMember(c => c.Receipts, opt => opt.Ignore())
            .AfterMap((src, dest) => dest.Receipts = null);

        this.CreateMap<Product, ProductModel>()
            .ForMember(pm => pm.CategoryName, opt => opt.MapFrom(x => x.Category.CategoryName))
            .ForMember(pm => pm.ReceiptDetailIds, opt => opt.MapFrom(x => x.ReceiptDetails.Select(rd => rd.Id)));

        this.CreateMap<ProductModel, Product>()
            .ForMember(p => p.Category, opt => opt.Ignore())
            .ForMember(p => p.ReceiptDetails, opt => opt.Ignore()) // Ігноруємо стандартну поведінку
            .AfterMap((src, dest) => dest.ReceiptDetails = null);

        this.CreateMap<ProductCategory, CategoryModel>()
            .ForMember(cm => cm.Name, c => c.MapFrom(x => x.CategoryName))
            .ForMember(cm => cm.ProductIds, c => c.MapFrom(x => x.Products.Select(p => p.Id)))
            .ReverseMap()
            .ForMember(x => x.Products, opt => opt.Ignore());

        this.CreateMap<Receipt, ReceiptModel>()
            .ForMember(rm => rm.ReceiptDetailsIds, opt => opt.MapFrom(r => r.ReceiptDetails.Select(rd => rd.Id)));

        this.CreateMap<ReceiptModel, Receipt>()
            .ForMember(r => r.Customer, opt => opt.Ignore()) // Ігноруємо навігаційну властивість
            .ForMember(r => r.ReceiptDetails, opt => opt.Ignore()) // Спочатку ігноруємо
            .AfterMap((src, dest) => dest.ReceiptDetails = null);  // Примусово ставимо null

        this.CreateMap<ReceiptDetail, ReceiptDetailModel>()
            .ReverseMap();
    }
}
