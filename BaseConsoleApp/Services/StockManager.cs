using System;

public class StockManager
{
    // Increase stock
    public void Increase(Product product, int amount)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product), "Product cannot be null.");

        if (amount <= 0)
            throw new ArgumentException("Amount to add must be greater than 0.");

        product.Stock += amount;
    }

    // Decrease stock
    public void Decrease(Product product, int amount)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product), "Product cannot be null.");

        if (amount <= 0)
            throw new ArgumentException("Amount to remove must be greater than 0.");

        if (product.Stock < amount)
            throw new InvalidOperationException("Cannot remove more stock than available.");

        product.Stock -= amount;
    }
}
