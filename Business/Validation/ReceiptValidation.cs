using Data.Entities;

namespace Business.Validation;

public static class ReceiptValidation
{
    public static void Validate(Receipt receipt, int receiptId)
    {
        if (receipt == null)
        {
            throw new MarketException($"Receipt with ID {receiptId} not found.");
        }

        if (receipt.OperationDate > DateTime.Now)
        {
            throw new MarketException($"Receipt ID {receiptId} has a future date and cannot be modified.");
        }

        if (receipt.ReceiptDetails == null || receipt.ReceiptDetails.Count == 0)
        {
            throw new MarketException($"No receipt details found for receipt ID {receiptId}.");
        }
    }
}
