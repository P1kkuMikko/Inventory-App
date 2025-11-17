public class ProductIdGenerator
{
    private int _counter;

    public ProductIdGenerator(int start = 1)
    {
        _counter = start;
    }

    public string NextId()
    {
        string id = $"P{_counter:D5}";
        _counter++;
        return id;
    }
}
