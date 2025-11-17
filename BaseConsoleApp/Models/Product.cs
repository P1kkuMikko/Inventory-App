using System;

namespace BaseConsoleApp.Models
{
    // Domain entity representing a single product in the inventory.
    public class Product
    {
        // Immutable unique identifier (generated elsewhere).
        public string Id { get; private set; }
        // Display name of the product.
        public string Name { get; private set; }
        // Classification/category.
        public ProductCategory Category { get; private set; }
        // Unit price (must be > 0).
        public decimal Price { get; private set; }
        // Current stock count (internal set for controlled mutation).
        public int Stock { get; internal set; }

        // Constructs a valid product instance; validates basic invariants.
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

        // Updates product name with validation.
        public void UpdateName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Name is required.");
            Name = newName;
        }

        // Updates category (no validation needed for enum).
        public void UpdateCategory(ProductCategory newCategory)
        {
            Category = newCategory;
        }

        // Updates price with validation.
        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new ArgumentException("Price must be greater than 0 €.");
            Price = newPrice;
        }

        // Human-readable summary representation.
        public override string ToString()
        {
            return $"[{Id}] {Name} | {Category} | Price: {Price:C} | Stock: {Stock}";
        }
    }
}
