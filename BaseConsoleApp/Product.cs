public class Product
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public ProductCategory Category { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    public Product(string id, string name, ProductCategory category, decimal price, int stock)
    {
        Id = id;
        Name = name;
        Category = category;
        Price = price;
        Stock = stock;
    }

    public void AddStock(int amount)
    {
        Stock += amount;
    }

    public void RemoveStock(int amount)
    {
        Stock -= amount;
    }

    public void UpdateName(string newName)
    {
        Name = newName;
    }

    public void UpdateCategory(ProductCategory newCategory)
    {
        Category = newCategory;
    }

    public void UpdatePrice(decimal newPrice)
    {
        Price = newPrice;
    }
}
