using System;

namespace BaseConsoleApp.Models
{
    /// <summary>
    /// Domain entity representing a single product in the inventory.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Immutable unique identifier (generated elsewhere).
        /// </summary>
        public string Id { get; private set; }

        /// <summary>
        /// Display name of the product.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Classification/category.
        /// </summary>
        public ProductCategory Category { get; private set; }

        /// <summary>
        /// Unit price (must be &gt; 0).
        /// </summary>
        public decimal Price { get; private set; }

        /// <summary>
        /// Current stock count (internal set for controlled mutation).
        /// </summary>
        public int Stock { get; internal set; }

        /// <summary>
        /// Constructs a valid product instance; validates basic invariants.
        /// </summary>
        /// <param name="id">Unique ID (non-empty).</param>
        /// <param name="name">Product name (non-empty).</param>
        /// <param name="category">Product category.</param>
        /// <param name="price">Unit price (&gt; 0).</param>
        /// <param name="stock">Initial stock (&gt;= 0).</param>
        /// <exception cref="ArgumentException">
        /// Thrown when any of the provided values violate invariants (e.g., empty fields, non-positive price, negative stock).
        /// </exception>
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

        /// <summary>
        /// Updates product name with validation.
        /// </summary>
        /// <param name="newName">New name (non-empty).</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="newName"/> is null or whitespace.</exception>
        public void UpdateName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Name is required.");
            Name = newName;
        }

        /// <summary>
        /// Updates category.
        /// </summary>
        /// <param name="newCategory">New category.</param>
        public void UpdateCategory(ProductCategory newCategory)
        {
            Category = newCategory;
        }

        /// <summary>
        /// Updates price with validation.
        /// </summary>
        /// <param name="newPrice">New unit price (&gt; 0).</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="newPrice"/> is not greater than zero.</exception>
        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new ArgumentException("Price must be greater than 0 €.");
            Price = newPrice;
        }

        /// <summary>
        /// Human-readable summary representation.
        /// </summary>
        /// <returns>Formatted string with ID, name, category, price, and stock.</returns>
        public override string ToString()
        {
            return $"[{Id}] {Name} | {Category} | Price: {Price:C} | Stock: {Stock}";
        }
    }
}
