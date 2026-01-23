using Business.Models;

namespace Business.Validation;

public static class ProductModelValidation
{
    public static void Validate(ProductModel model)
    {
        if (model == null)
        {
            throw new MarketException("Product model cannot be null.");
        }
        else if (string.IsNullOrEmpty(model.ProductName))
        {
            throw new MarketException("Product name cannot be null or empty.");
        }
        else if (model.Price < 0)
        {
            throw new MarketException("Product price cannot be negative.");
        }
    }
}
