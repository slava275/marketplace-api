using Business.Models;

namespace Business.Validation;

public static class CategoryModelValidation
{
    public static void Validate(CategoryModel model)
    {
        if (model == null)
        {
            throw new MarketException("Category model cannot be null.");
        }
        else if (string.IsNullOrWhiteSpace(model.Name))
        {
            throw new MarketException("Category name cannot be null or empty.");
        }
    }
}
