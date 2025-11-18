namespace BaseConsoleApp.Models
{
    /// <summary>
    /// Enum defining product classification categories.
    /// </summary>
    public enum ProductCategory
    {
        Food,
        Drinks,
        Electronics,
        Clothing,
        Other
    }

    /// <summary>
    /// Enum specifying search mode (by ID or by Name).
    /// </summary>
    public enum SearchType
    {
        Id,
        Name
    }
}