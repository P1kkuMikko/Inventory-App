public class ProductIdGenerator
{
    private int counter = 0;

    public ProductIdGenerator() { }

    public ProductIdGenerator(int start)
    {
        counter = start;
    }

    public string NextId()
    {
        counter++;
        return $"P{counter:00000}";
    }

    public void SetCounter(int value)
    {
        if (value > counter)
            counter = value;
    }
}
