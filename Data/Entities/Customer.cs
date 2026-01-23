using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index(nameof(PersonId), IsUnique = true)]
public class Customer : BaseEntity
{
    public int PersonId { get; set; }

    public int DiscountValue { get; set; }

    [ForeignKey("PersonId")]
    public Person Person { get; set; }

    public ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();
}
