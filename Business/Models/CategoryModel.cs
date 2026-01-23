namespace Business.Models;

public class CategoryModel
{
    public int Id { get; set; }

    public string Name { get; set; }

    public ICollection<int> ProductIds { get; set; } = new List<int>();
}
