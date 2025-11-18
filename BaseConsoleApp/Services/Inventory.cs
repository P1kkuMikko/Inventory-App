using BaseConsoleApp.Models;

namespace BaseConsoleApp.Services
{
    /// <summary>
    /// Core domain service managing a collection of products and stock changes.
    /// </summary>
    public class Inventory
    {
        /// <summary>
        /// In-memory product storage (list preserves insertion order).
        /// Uses C# 12 collection expression for initialization.
        /// </summary>
        private readonly List<Product> products = [];

        /// <summary>
        /// Generates sequential product IDs (e.g., P00001, P00002, ...).
        /// </summary>
        private readonly ProductIdGenerator idGenerator = new();

        /// <summary>
        /// Exposes read-only product collection to consumers.
        /// </summary>
        public IReadOnlyCollection<Product> Products => products.AsReadOnly();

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

        public void ForceAddLoadedProduct(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            if (products.Any(p => p.Id == product.Id))
                throw new InvalidOperationException($"Duplicate product ID: {product.Id}");

            products.Add(product);

            if (int.TryParse(product.Id.AsSpan(1), out int idNumber))
            {
                idGenerator.SetCounter(idNumber);
            }
        }

        public (bool Success, string Message) RemoveProductById(string id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return (false, "Product not found.");
            products.Remove(product);
            return (true, $"Product removed: {product.Name}");
        }

        public (bool Success, string Message) RemoveProductByName(string name)
        {
            var product = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (product == null) return (false, "Product not found.");
            products.Remove(product);
            return (true, $"Product removed: {product.Name}");
        }

        public List<Product> FindProducts(string searchTerm, SearchType searchType)
        {
            return searchType switch
            {
                SearchType.Id => [.. products.Where(p => p.Id.Contains(
                                        searchTerm,
                                        System.StringComparison.OrdinalIgnoreCase))],

                SearchType.Name => [.. products.Where(p => p.Name.Contains(
                                        searchTerm,
                                        System.StringComparison.OrdinalIgnoreCase))],
                _ => []
            };
        }

        public List<Product> ListByCategory(ProductCategory category)
        {
            return [.. products.Where(p => p.Category == category)];
        }

        public List<Product> ListLowStock(int threshold)
        {
            return [.. products.Where(p => p.Stock <= threshold)];
        }

        public List<Product> ListAllProducts()
        {
            return [.. products];
        }

        public (bool Success, string Message) AddStock(string id, int amount)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return (false, "Product not found.");

            try
            {
                product.AddStock(amount);
                return (true, $"Stock increased. New stock: {product.Stock}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool Success, string Message) AddStockByName(string name, int amount)
        {
            var product = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (product == null) return (false, "Product not found.");

            try
            {
                product.AddStock(amount);
                return (true, $"Stock increased. New stock: {product.Stock}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool Success, string Message) RemoveStock(string id, int amount)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return (false, "Product not found.");

            try
            {
                product.RemoveStock(amount);
                return (true, $"Stock decreased. New stock: {product.Stock}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool Success, string Message) RemoveStockByName(string name, int amount)
        {
            var product = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (product == null) return (false, "Product not found.");

            try
            {
                product.RemoveStock(amount);
                return (true, $"Stock decreased. New stock: {product.Stock}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    
        // ===== Product details update methods =====

        public (bool Success, string Message) UpdateNameById(string id, string newName)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return (false, "Product not found.");
            try
            {
                product.UpdateName(newName);
                return (true, $"Name updated. New name: {product.Name}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool Success, string Message) UpdateNameByName(string name, string newName)
        {
            var product = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (product == null) return (false, "Product not found.");
            try
            {
                product.UpdateName(newName);
                return (true, $"Name updated. New name: {product.Name}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool Success, string Message) UpdateCategoryById(string id, ProductCategory newCategory)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return (false, "Product not found.");
            product.UpdateCategory(newCategory);
            return (true, $"Category updated. New category: {product.Category}");
        }

        public (bool Success, string Message) UpdateCategoryByName(string name, ProductCategory newCategory)
        {
            var product = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (product == null) return (false, "Product not found.");
            product.UpdateCategory(newCategory);
            return (true, $"Category updated. New category: {product.Category}");
        }

        public (bool Success, string Message) UpdatePriceById(string id, decimal newPrice)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return (false, "Product not found.");
            try
            {
                product.UpdatePrice(newPrice);
                return (true, $"Price updated. New price: {product.Price:C}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool Success, string Message) UpdatePriceByName(string name, decimal newPrice)
        {
            var product = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (product == null) return (false, "Product not found.");
            try
            {
                product.UpdatePrice(newPrice);
                return (true, $"Price updated. New price: {product.Price:C}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
