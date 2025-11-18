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

        /// <summary>
        /// Adds a new product with a generated ID and returns the operation status and the added product.
        /// </summary>
        /// <param name="name">Product name (non-empty).</param>
        /// <param name="category">Product category.</param>
        /// <param name="price">Unit price &gt; 0.</param>
        /// <param name="stock">Initial stock &gt;= 0.</param>
        /// <returns>
        /// A tuple (Success, Message, AddedProduct) where:
        /// Success indicates whether the product was added,
        /// Message contains a user-friendly description,
        /// and AddedProduct is the created product when successful; otherwise null.
        /// </returns>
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

        /// <summary>
        /// Force-adds a product (used when loading persisted data) and updates the ID counter.
        /// </summary>
        /// <param name="product">The loaded product to add.</param>
        /// <remarks>
        /// Synchronizes the ID generator counter with the product's ID, expecting pattern like "P&lt;number&gt;".
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="product"/> is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when a product with the same ID already exists.</exception>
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

        /// <summary>
        /// Removes a product by unique ID.
        /// </summary>
        /// <param name="id">The product ID.</param>
        /// <returns>A tuple (Success, Message) describing the outcome.</returns>
        public (bool Success, string Message) RemoveProductById(string id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return (false, "Product not found.");
            products.Remove(product);
            return (true, $"Product removed: {product.Name}");
        }

        /// <summary>
        /// Removes a product by name (case-insensitive first match).
        /// </summary>
        /// <param name="name">The product name (case-insensitive match).</param>
        /// <returns>A tuple (Success, Message) describing the outcome.</returns>
        public (bool Success, string Message) RemoveProductByName(string name)
        {
            var product = products.FirstOrDefault(p =>
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (product == null) return (false, "Product not found.");
            products.Remove(product);
            return (true, $"Product removed: {product.Name}");
        }

        /// <summary>
        /// Finds products by substring search in ID or Name (case-insensitive).
        /// </summary>
        /// <param name="searchTerm">The substring to search for.</param>
        /// <param name="searchType">Determines whether to search by ID or Name.</param>
        /// <returns>A list of matching products (may be empty).</returns>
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

        /// <summary>
        /// Lists products for a specific category.
        /// </summary>
        /// <param name="category">The category to filter by.</param>
        /// <returns>A list of products in the specified category.</returns>
        public List<Product> ListByCategory(ProductCategory category)
        {
            return [.. products.Where(p => p.Category == category)];
        }

        /// <summary>
        /// Lists products whose stock is at or below the specified threshold.
        /// </summary>
        /// <param name="threshold">The stock threshold (inclusive).</param>
        /// <returns>A list of products with stock &lt;= threshold.</returns>
        public List<Product> ListLowStock(int threshold)
        {
            return [.. products.Where(p => p.Stock <= threshold)];
        }

        /// <summary>
        /// Returns a shallow copy list of all products.
        /// </summary>
        /// <returns>A new list containing all products.</returns>
        public List<Product> ListAllProducts()
        {
            return [.. products];
        }

        /// <summary>
        /// Increases stock by amount for the product identified by ID.
        /// </summary>
        /// <param name="id">The product ID.</param>
        /// <param name="amount">Amount to add (&gt; 0).</param>
        /// <returns>A tuple (Success, Message) describing the outcome.</returns>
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

        /// <summary>
        /// Increases stock by amount for the product identified by name.
        /// </summary>
        /// <param name="name">The product name (case-insensitive match).</param>
        /// <param name="amount">Amount to add (&gt; 0).</param>
        /// <returns>A tuple (Success, Message) describing the outcome.</returns>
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

        /// <summary>
        /// Decreases stock by amount for the product identified by ID.
        /// </summary>
        /// <param name="id">The product ID.</param>
        /// <param name="amount">Amount to remove (&gt; 0).</param>
        /// <returns>A tuple (Success, Message) describing the outcome.</returns>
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

        /// <summary>
        /// Decreases stock by amount for the product identified by name.
        /// </summary>
        /// <param name="name">The product name (case-insensitive match).</param>
        /// <param name="amount">Amount to remove (&gt; 0).</param>
        /// <returns>A tuple (Success, Message) describing the outcome.</returns>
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
