using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

public class ReceiptDetail : BaseEntity
{
    public int ReceiptId { get; set; }

    public int ProductId { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal DiscountUnitPrice { get; set; }

    public int Quantity { get; set; }

    [ForeignKey("ReceiptId")]
    public Receipt Receipt { get; set; }

    [ForeignKey("ProductId")]
    public Product Product { get; set; }
}
