using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

public class Receipt : BaseEntity
{
    public int CustomerId { get; set; }

    public DateTime OperationDate { get; set; }

    public bool IsCheckedOut { get; set; }

    [ForeignKey("CustomerId")]
    public Customer Customer { get; set; }

    public ICollection<ReceiptDetail> ReceiptDetails { get; set; } = new List<ReceiptDetail>();
}
