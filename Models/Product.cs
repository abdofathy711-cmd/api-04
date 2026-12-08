namespace JwtProductsApi.Models;

// A simple product stored only in memory.
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
