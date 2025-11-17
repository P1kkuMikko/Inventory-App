public class Product
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public ProductCategory Category { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    public Product(string id, string name, ProductCategory category, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Id is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (price < 0)
            throw new ArgumentException("Price must be >= 0.");

        if (stock < 0)
            throw new ArgumentException("Stock must be >= 0.");

        Id = id;
        Name = name;
        Category = category;
        Price = price;
        Stock = stock;
    }

    public void AddStock(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than 0.");

        Stock += amount;
    }

    public void RemoveStock(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than 0.");

        if (amount > Stock)
            throw new InvalidOperationException("Not enough stock.");

        Stock -= amount;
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
        if (newPrice < 0)
            throw new ArgumentException("Price must be >= 0.");

        Price = newPrice;
    }