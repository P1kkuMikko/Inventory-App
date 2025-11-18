namespace BaseConsoleApp.Services
{
    /// <summary>
    /// Utility class generating sequential product IDs with a fixed prefix.
    /// </summary>
    public class ProductIdGenerator
    {
        /// <summary>
        /// Internal numeric counter (incremented per generated ID).
        /// </summary>
        private int counter = 0;

        /// <summary>
        /// Initializes a new instance starting at zero.
        /// </summary>
        public ProductIdGenerator() { }

        /// <summary>
        /// Initializes a new instance with a custom starting value (e.g., when restoring persisted state).
        /// </summary>
        /// <param name="start">Starting counter value.</param>
        public ProductIdGenerator(int start)
        {
            counter = start;
        }

        /// <summary>
        /// Produces the next ID in the format P00001, P00002, ...
        /// </summary>
        /// <returns>The next sequential product ID.</returns>
        public string NextId()
        {
            counter++;
            return $"P{counter:00000}";
        }

        /// <summary>
        /// Updates the internal counter only if the provided value advances the sequence (idempotent).
        /// </summary>
        /// <param name="value">New counter value to apply if greater than the current counter.</param>
        public void SetCounter(int value)
        {
            if (value > counter)
                counter = value;
        }
    }
}