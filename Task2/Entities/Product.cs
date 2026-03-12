namespace Task2.Entities;

public class Product
{
    public Product(int id, string name, decimal price, bool isAvailable, string description)
    {
        Id = id;
        Name = name;
        Price = price;
        IsAvailable = isAvailable;
        Description = description;
    }
    
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
    public string? Description { get; set; }

    public override string ToString()
    {
        string isAvailableText = IsAvailable ? "is available" : "isn't available";
        return $"{Id}: {Name} - {Price}$ {isAvailableText} \n{Description}";
    }
}