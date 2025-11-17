using BaseConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BaseConsoleApp.Services
{
    // Core domain service managing a collection of products and stock changes.
    public class Inventory
    {
        // In-memory product storage (list preserves insertion order).
        // C# 12 collection expression used for initialization.
        private readonly List<Product> products = [];

        // Generates sequential product IDs (e.g., P1, P2, ...).
        private readonly ProductIdGenerator idGenerator = new();

        // Exposes read-only product collection to consumers.
        public IReadOnlyCollection<Product> Products => products.AsReadOnly();

        // Adds a new product with generated ID; returns tuple with status and new product.
        public (bool Success, string Message, Product? AddedProduct) AddProduct(
            string name,
            ProductCategory category,
            decimal price,
            int stock)
        {
            try
            {
                string id = idGenerator.NextId();
                var product = new Product(id, name, category, price, stock);
                products.Add(product);
                return (true, $"Product added: {product}", product);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        // Force-adds a product (used when loading persisted data) and updates ID counter.
        public void ForceAddLoadedProduct(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            if (products.Any(p => p.Id == product.Id))
                throw new InvalidOperationException($"Duplicate product ID: {product.Id}");

            products.Add(product);

            // Sync ID generator counter with loaded product ID (expects pattern like 'P<number>').
            if (int.TryParse(product.Id.AsSpan(1), out int idNumber))
            {
                idGenerator.SetCounter(idNumber);
            }
        }

        // Removes product by unique ID.
        public (bool Success, string Message) RemoveProductById(string id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return (false, "Product not found.");
            products.Remove(product);
            return (true, $"Product removed: {product.Name}");
        }

        // Removes product by name (case-insensitive first match).
        public (bool Success, string Message) RemoveProductByName(string name)
        {
            var product = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (product == null) return (false, "Product not found.");
            products.Remove(product);
            return (true, $"Product removed: {product.Name}");
        }

        // Finds products either by exact ID or substring in Name.  
        public List<Product> FindProducts(string searchTerm, SearchType searchType)
        {
            return searchType switch
            {
                SearchType.Id => [.. products.Where(p => p.Id == searchTerm)],
                SearchType.Name => [.. products.Where(p => p.Name.Contains(
                                            searchTerm,
                                            StringComparison.OrdinalIgnoreCase))],
                _ => []
            };
        }

        // Lists products for a specific category.
        public List<Product> ListByCategory(ProductCategory category)
        {
            return [.. products.Where(p => p.Category == category)];
        }

        // Lists products whose stock is at or below threshold.
        public List<Product> ListLowStock(int threshold)
        {
            return [.. products.Where(p => p.Stock <= threshold)];
        }

        // Returns a shallow copy list of all products.
        public List<Product> ListAllProducts()
        {
            return [.. products];
        }

        // Increases stock by amount for product identified by ID.
        public (bool Success, string Message) AddStock(string id, int amount)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return (false, "Product not found.");

            try
            {
                StockManager.Increase(product, amount);
                return (true, $"Stock increased. New stock: {product.Stock}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // Increases stock by amount for product identified by Name.
        public (bool Success, string Message) AddStockByName(string name, int amount)
        {
            var product = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (product == null) return (false, "Product not found.");

            try
            {
                StockManager.Increase(product, amount);
                return (true, $"Stock increased. New stock: {product.Stock}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // Decreases stock by amount for product identified by ID.
        public (bool Success, string Message) RemoveStock(string id, int amount)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return (false, "Product not found.");

            try
            {
                StockManager.Decrease(product, amount);
                return (true, $"Stock decreased. New stock: {product.Stock}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // Decreases stock by amount for product identified by Name.
        public (bool Success, string Message) RemoveStockByName(string name, int amount)
        {
            var product = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (product == null) return (false, "Product not found.");

            try
            {
                StockManager.Decrease(product, amount);
                return (true, $"Stock decreased. New stock: {product.Stock}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
