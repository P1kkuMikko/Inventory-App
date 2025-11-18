using System;
using System.Text.Json.Serialization;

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
        [JsonInclude]
        public string Id { get; private set; } = string.Empty;

        /// <summary>
        /// Display name of the product.
        /// </summary>
        [JsonInclude]
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// Classification/category.
        /// </summary>
        [JsonInclude]
        public ProductCategory Category { get; private set; }

        /// <summary>
        /// Unit price (must be ≥ 0).
        /// </summary>
        [JsonInclude]
        public decimal Price { get; private set; }

        /// <summary>
        /// Current stock count (read-only externally).
        /// </summary>
        [JsonInclude]
        public int Stock { get; private set; }

        /// <summary>
        /// Parameterless constructor for JSON deserialization.
        /// </summary>
        public Product() { }

        /// <summary>
        /// Constructs a valid product instance; validates basic invariants.
        /// </summary>
        /// <param name="id">Unique ID (non-empty).</param>
        /// <param name="name">Product name (trimmed, length 2–100).</param>
        /// <param name="category">Product category.</param>
        /// <param name="price">Unit price (≥ 0).</param>
        /// <param name="stock">Initial stock (≥ 0).</param>
        /// <exception cref="ArgumentException">
        /// Thrown when any of the provided values violate invariants (e.g., invalid name length, negative price, negative stock).
        /// </exception>
        public Product(string id, string name, ProductCategory category, decimal price, int stock)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Id is required.", nameof(id));

            string trimmedName = (name ?? string.Empty).Trim();
            if (trimmedName.Length < 2 || trimmedName.Length > 100)
                throw new ArgumentException("Name length must be between 2 and 100 characters.", nameof(name));

            if (price < 0)
                throw new ArgumentException("Price must be ≥ 0.", nameof(price));

            if (stock < 0)
                throw new ArgumentException("Stock cannot be less than 0.", nameof(stock));

            Id = id;
            Name = trimmedName;
            Category = category;
            Price = price;
            Stock = stock;
        }

        /// <summary>
        /// Updates product name with validation (trim + length 2–100).
        /// </summary>
        /// <param name="newName">New name (trimmed, length 2–100).</param>
        /// <exception cref="ArgumentException">Thrown when the name is invalid.</exception>
        public void UpdateName(string newName)
        {
            string trimmed = (newName ?? string.Empty).Trim();
            if (trimmed.Length < 2 || trimmed.Length > 100)
                throw new ArgumentException("Name length must be between 2 and 100 characters.", nameof(newName));
            Name = trimmed;
        }

        /// <summary>
        /// Updates category.
        /// </summary>
        public void UpdateCategory(ProductCategory newCategory) => Category = newCategory;

        /// <summary>
        /// Updates price (≥ 0).
        /// </summary>
        /// <param name="newPrice">New unit price (≥ 0).</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="newPrice"/> is negative.</exception>
        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentException("Price must be ≥ 0.", nameof(newPrice));
            Price = newPrice;
        }

        /// <summary>
        /// Increases stock; validates positive amount.
        /// </summary>
        /// <param name="amount">Amount to add (> 0).</param>
        /// <exception cref="ArgumentException">Thrown when amount ≤ 0.</exception>
        public void AddStock(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be > 0.", nameof(amount));

            if (Stock > int.MaxValue - amount)
                throw new OverflowException("Stock overflow.");

            Stock += amount;
        }

        /// <summary>
        /// Decreases stock; validates positive amount and sufficient stock.
        /// </summary>
        /// <param name="amount">Amount to remove (> 0).</param>
        /// <exception cref="ArgumentException">Thrown when amount ≤ 0.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is not enough stock.</exception>
        public void RemoveStock(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be > 0.", nameof(amount));
            if (Stock < amount)
                throw new InvalidOperationException("Not enough stock.");
            Stock -= amount;
        }

        /// <summary>
        /// Human-readable summary representation.
        /// </summary>
        public override string ToString()
        {
            return $"[{Id}] {Name} | {Category} | Price: {Price:C} | Stock: {Stock}";
        }
    }
}
