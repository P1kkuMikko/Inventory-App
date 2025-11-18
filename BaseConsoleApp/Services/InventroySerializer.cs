using BaseConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BaseConsoleApp.Services
{
    /// <summary>
    /// Persistence helper for saving/loading inventory products to a JSON file.
    /// </summary>
    public class InventorySerializer
    {
        /// <summary>
        /// Resolves project root (three levels up from bin/Debug/net8.0). Works for Debug runs.
        /// </summary>
        private static readonly string ProjectRoot =
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

        /// <summary>
        /// Target file path for persisted inventory data (placed in project root).
        /// </summary>
        private readonly string filePath = Path.Combine(ProjectRoot, "inventory.json");

        /// <summary>
        /// Shared JSON options (pretty printing + enum as strings).
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        /// <summary>
        /// Ensures the JSON file exists; creates an empty array if missing.
        /// </summary>
        private void EnsureFile()
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "[]");
            }
        }

        /// <summary>
        /// Serializes the current products collection to disk.
        /// </summary>
        /// <param name="inventory">The inventory whose products are persisted.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="inventory"/> is null.</exception>
        public void Save(Inventory inventory)
        {
            ArgumentNullException.ThrowIfNull(inventory);
            EnsureFile();
            string json = JsonSerializer.Serialize(inventory.Products, JsonOptions);
            File.WriteAllText(filePath, json);
        }

        /// <summary>
        /// Loads products from disk file (creating the file if necessary) and injects them into the inventory.
        /// </summary>
        /// <param name="inventory">The target inventory that receives loaded products.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="inventory"/> is null.</exception>
        public void Load(Inventory inventory)
        {
            ArgumentNullException.ThrowIfNull(inventory);
            EnsureFile();

            string json = File.ReadAllText(filePath);
            var products = JsonSerializer.Deserialize<List<Product>>(json, JsonOptions);
            if (products == null) return;

            foreach (var product in products)
                inventory.ForceAddLoadedProduct(product);
        }
    }
}