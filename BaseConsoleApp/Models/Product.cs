using System;

public class Product
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public ProductCategory Category { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; internal set; }

    public Product(string id, string name, ProductCategory category, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Id is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (price <= 0)
            throw new ArgumentException("Price must be greater than 0 €.");

        if (stock < 0)
            throw new ArgumentException("Stock cannot be less than 0.");

        Id = id;
        Name = name;
        Category = category;
        Price = price;
        Stock = stock;
    }

    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Name is required.");
        Name = newName;
    }

    public void UpdateCategory(ProductCategory newCategory)
    {
        Category = newCategory;
    }

    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice <= 0)
            throw new ArgumentException("Price must be greater than 0 €.");
        Price = newPrice;
    }

    public override string ToString()
    {
        return $"[{Id}] {Name} | {Category} | Price: {Price:C} | Stock: {Stock}";
    }
}