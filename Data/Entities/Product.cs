using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

public class Product : BaseEntity
{
    public int ProductCategoryId { get; set; }

    public string ProductName { get; set; }

    public decimal Price { get; set; }

    [ForeignKey("ProductCategoryId")]
    public ProductCategory Category { get; set; }

    public ICollection<ReceiptDetail> ReceiptDetails { get; set; } = new List<ReceiptDetail>();
}
