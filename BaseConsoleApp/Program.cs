using BaseConsoleApp.Models;
using BaseConsoleApp.Services;
using System;

// Entry point console program handling user interaction and delegating to Inventory.
class Program
{
    static void Main()
    {
        var inventory = new Inventory();
        var serializer = new InventorySerializer();

        serializer.Load(inventory);
        RunMenu(inventory);
        serializer.Save(inventory);
    }

    static void RunMenu(Inventory inventory)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== INVENTORY MENU ===");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Remove Product by ID");
            Console.WriteLine("3. Remove Product by Name");
            Console.WriteLine("4. Add Stock to Product by ID");
            Console.WriteLine("5. Add Stock to Product by Name");
            Console.WriteLine("6. Remove Stock from Product by ID");
            Console.WriteLine("7. Remove Stock from Product by Name");
            Console.WriteLine("8. List All Products");
            Console.WriteLine("9. List Products by Category");
            Console.WriteLine("10. List Low Stock Products");
            Console.WriteLine("11. Search Products by ID or Name");
            Console.WriteLine("0. Exit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1": AddProduct(inventory); break;
                case "2": RemoveProductById(inventory); break;
                case "3": RemoveProductByName(inventory); break;
                case "4": ModifyStockById(inventory, true); break;
                case "5": ModifyStockByName(inventory, true); break;
                case "6": ModifyStockById(inventory, false); break;
                case "7": ModifyStockByName(inventory, false); break;
                case "8": ListAllProducts(inventory); break;
                case "9": ListByCategory(inventory); break;
                case "10": ListLowStock(inventory); break;
                case "11": SearchProducts(inventory); break;
                case "0": running = false; break;
                default: Console.WriteLine("Invalid option. Try again."); break;
            }
        }
    }

    static void AddProduct(Inventory inventory)
    {
        string name;
        do
        {
            Console.Write("Name: ");
            name = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
                Console.WriteLine("Name cannot be empty.");
        } while (string.IsNullOrWhiteSpace(name));

        int categoryInt;
        while (true)
        {
            Console.Write("Category (0:Food,1:Drinks,2:Electronics,3:Clothing,4:Other): ");
            if (int.TryParse(Console.ReadLine(), out categoryInt) &&
                Enum.IsDefined(typeof(ProductCategory), categoryInt))
                break;
            Console.WriteLine("Invalid category. Please enter 0–4.");
        }
        ProductCategory category = (ProductCategory)categoryInt;

        decimal price;
        while (true)
        {
            Console.Write("Price (> 0): ");
            if (decimal.TryParse(Console.ReadLine(), out price) && price > 0m)
                break;
            Console.WriteLine("Invalid price. Must be a number > 0.");
        }

        int stock;
        while (true)
        {
            Console.Write("Initial Stock (>= 0): ");
            if (int.TryParse(Console.ReadLine(), out stock) && stock >= 0)
                break;
            Console.WriteLine("Invalid stock. Must be a whole number >= 0.");
        }

        (_, string message, _) = inventory.AddProduct(name, category, price, stock);
        Console.WriteLine(message);
    }

    static void RemoveProductById(Inventory inventory)
    {
        Console.Write("Enter Product ID: ");
        string id = Console.ReadLine() ?? string.Empty;
        (_, string message) = inventory.RemoveProductById(id);
        Console.WriteLine(message);
    }

    static void RemoveProductByName(Inventory inventory)
    {
        Console.Write("Enter Product Name: ");
        string name = Console.ReadLine() ?? string.Empty;
        (_, string message) = inventory.RemoveProductByName(name);
        Console.WriteLine(message);
    }

    static void ModifyStockById(Inventory inventory, bool add)
    {
        Console.Write("Enter Product ID: ");
        string id = Console.ReadLine() ?? string.Empty;

        int amount;
        while (true)
        {
            Console.Write("Enter Amount (> 0): ");
            if (int.TryParse(Console.ReadLine(), out amount) && amount > 0)
                break;
            Console.WriteLine("Invalid amount. Must be > 0.");
        }

        (_, string message) = add ? inventory.AddStock(id, amount) : inventory.RemoveStock(id, amount);
        Console.WriteLine(message);
    }

    static void ModifyStockByName(Inventory inventory, bool add)
    {
        Console.Write("Enter Product Name: ");
        string name = Console.ReadLine() ?? string.Empty;

        int amount;
        while (true)
        {
            Console.Write("Enter Amount (> 0): ");
            if (int.TryParse(Console.ReadLine(), out amount) && amount > 0)
                break;
            Console.WriteLine("Invalid amount. Must be > 0.");
        }

        (_, string message) = add ? inventory.AddStockByName(name, amount) : inventory.RemoveStockByName(name, amount);
        Console.WriteLine(message);
    }

    static void ListAllProducts(Inventory inventory)
    {
        var list = inventory.ListAllProducts();
        if (list.Count == 0)
        {
            Console.WriteLine("Inventory is empty.");
            return;
        }
        foreach (var p in list)
            Console.WriteLine(p);
    }

    static void ListByCategory(Inventory inventory)
    {
        int categoryInt;
        while (true)
        {
            Console.Write("Category (0:Food,1:Drinks,2:Electronics,3:Clothing,4:Other): ");
            if (int.TryParse(Console.ReadLine(), out categoryInt) &&
                Enum.IsDefined(typeof(ProductCategory), categoryInt))
                break;
            Console.WriteLine("Invalid category. Please enter 0–4.");
        }
        ProductCategory category = (ProductCategory)categoryInt;

        var list = inventory.ListByCategory(category);
        if (list.Count == 0)
        {
            Console.WriteLine("No products found in that category.");
            return;
        }
        foreach (var p in list)
            Console.WriteLine(p);
    }

    static void ListLowStock(Inventory inventory)
    {
        int threshold;
        while (true)
        {
            Console.Write("Enter stock threshold (>= 0): ");
            if (int.TryParse(Console.ReadLine(), out threshold) && threshold >= 0)
                break;
            Console.WriteLine("Invalid threshold. Must be >= 0.");
        }

        var list = inventory.ListLowStock(threshold);
        if (list.Count == 0)
        {
            Console.WriteLine("No products at or below that stock level.");
            return;
        }
        foreach (var p in list)
            Console.WriteLine(p);
    }

    static void SearchProducts(Inventory inventory)
    {
        int searchInt;
        while (true)
        {
            Console.Write("Search by (0:ID,1:Name): ");
            if (int.TryParse(Console.ReadLine(), out searchInt) &&
                Enum.IsDefined(typeof(SearchType), searchInt))
                break;
            Console.WriteLine("Invalid option. Enter 0 or 1.");
        }
        SearchType searchType = (SearchType)searchInt;

        string term;
        do
        {
            Console.Write("Enter search term: ");
            term = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(term))
                Console.WriteLine("Search term cannot be empty.");
        } while (string.IsNullOrWhiteSpace(term));

        var results = inventory.FindProducts(term, searchType);
        if (results.Count == 0)
        {
            Console.WriteLine("No products found.");
            return;
        }
        foreach (var p in results)
            Console.WriteLine(p);
    }
}
