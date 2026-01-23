using Business.Models;

namespace Business.Validation;

public static class ReceiptValidation
{
    public static void Validate(ReceiptModel receipt, int receiptId)
    {
        if (receipt == null)
        {
            throw new MarketException($"Receipt with ID {receiptId} not found.");
        }

        if (receipt.OperationDate > DateTime.Now)
        {
            throw new MarketException($"Receipt ID {receiptId} has a future date and cannot be modified.");
        }
    }
}
