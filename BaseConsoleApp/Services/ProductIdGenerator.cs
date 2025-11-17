namespace BaseConsoleApp.Services
{
    // Utility class generating sequential product IDs with a fixed prefix.
    public class ProductIdGenerator
    {
        // Internal numeric counter (incremented per generated ID).
        private int counter = 0;

        // Default constructor starts at zero.
        public ProductIdGenerator() { }

        // Allows custom starting value (e.g., when restoring persisted state).
        public ProductIdGenerator(int start)
        {
            counter = start;
        }

        // Produces next ID in format P00001, P00002, ...
        public string NextId()
        {
            counter++;
            return $"P{counter:00000}";
        }

        // Updates counter only if provided value advances sequence (idempotent).
        public void SetCounter(int value)
        {
            if (value > counter)
                counter = value;
        }
    }
}
    