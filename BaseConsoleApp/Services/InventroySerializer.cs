using BaseConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BaseConsoleApp.Services
{
    // Persistence helper for saving/loading inventory products to a JSON file.
    public class InventorySerializer
    {
        // Resolve project root (three levels up from bin/Debug/net8.0). Works for Debug runs.
        private static readonly string ProjectRoot =
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

        // Place the file in the project root instead of the build output folder.
        private readonly string filePath = Path.Combine(ProjectRoot, "inventory.json");

        // Shared JSON options (pretty printing + enum as strings).
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        // Ensures the file exists; creates empty JSON array if missing.
        private void EnsureFile()
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "[]");
            }
        }

        // Serializes current products collection to disk.
        public void Save(Inventory inventory)
        {
            ArgumentNullException.ThrowIfNull(inventory);
            EnsureFile();
            string json = JsonSerializer.Serialize(inventory.Products, JsonOptions);
            File.WriteAllText(filePath, json);
        }

        // Loads products from disk file (if exists) and injects them into inventory.
        public void Load(Inventory inventory)
        {
            ArgumentNullException.ThrowIfNull(inventory);
            EnsureFile(); // guarantees file exists; may be empty.

            string json = File.ReadAllText(filePath);
            var products = JsonSerializer.Deserialize<List<Product>>(json, JsonOptions);
            if (products == null) return;

            foreach (var product in products)
                inventory.ForceAddLoadedProduct(product);
        }
    }
}