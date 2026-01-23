using Business.Models;

namespace Business.Validation;

public static class CustomerModelValidation
{
    public static void Validate(CustomerModel model)
    {
        if (model == null)
        {
            throw new MarketException("null");
        }
        else if (string.IsNullOrWhiteSpace(model.Name))
        {
            throw new MarketException("null name");
        }
        else if (string.IsNullOrWhiteSpace(model.Surname))
        {
            throw new MarketException("null surname");
        }
        else if (model.BirthDate > DateTime.Today || model.BirthDate < new DateTime(1925, 1, 1))
        {
            throw new MarketException("invalid date");
        }
        else if (model.DiscountValue < 0 || model.DiscountValue > 100)
        {
            throw new MarketException("invalid discount");
        }
    }
}
