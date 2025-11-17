using BaseConsoleApp.Models;
using System;

namespace BaseConsoleApp.Services
{
    // Static utility for adjusting stock values with validation.
    public static class StockManager
    {
        // Increases stock; validates product and positive amount.
        public static void Increase(Product product, int amount)
        {
            ArgumentNullException.ThrowIfNull(product);
            if (amount <= 0) throw new ArgumentException("Amount must be > 0.", nameof(amount));
            product.Stock += amount;
        }

        // Decreases stock; ensures product not null, amount positive, and sufficient stock.
        public static void Decrease(Product product, int amount)
        {
            ArgumentNullException.ThrowIfNull(product);
            if (amount <= 0) throw new ArgumentException("Amount must be > 0.", nameof(amount));
            if (product.Stock < amount) throw new InvalidOperationException("Not enough stock.");
            product.Stock -= amount;
        }
    }
}
