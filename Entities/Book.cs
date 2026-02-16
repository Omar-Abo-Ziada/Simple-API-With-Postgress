namespace WebApplication1.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string Category { get; set; } = default!;
    public decimal Price { get; set; }
}
