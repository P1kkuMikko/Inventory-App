using BaseConsoleApp.Models;
using System;

namespace BaseConsoleApp.Services
{
    /// <summary>
    /// Static utility for adjusting stock values with validation.
    /// </summary>
    public static class StockManager
    {
        /// <summary>
        /// Increases stock; validates product and positive amount.
        /// </summary>
        /// <param name="product">The product whose stock will increase.</param>
        /// <param name="amount">Amount to add (&gt; 0).</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="product"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="amount"/> is not greater than zero.</exception>
        public static void Increase(Product product, int amount)
        {
            ArgumentNullException.ThrowIfNull(product);
            if (amount <= 0) throw new ArgumentException("Amount must be > 0.", nameof(amount));
            product.Stock += amount;
        }

        /// <summary>
        /// Decreases stock; ensures product not null, amount positive, and sufficient stock.
        /// </summary>
        /// <param name="product">The product whose stock will decrease.</param>
        /// <param name="amount">Amount to remove (&gt; 0).</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="product"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="amount"/> is not greater than zero.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is not enough stock.</exception>
        public static void Decrease(Product product, int amount)
        {
            ArgumentNullException.ThrowIfNull(product);
            if (amount <= 0) throw new ArgumentException("Amount must be > 0.", nameof(amount));
            if (product.Stock < amount) throw new InvalidOperationException("Not enough stock.");
            product.Stock -= amount;
        }
    }
}
