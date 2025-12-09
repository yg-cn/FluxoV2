namespace QuickStart.Sample.Domain;

public sealed class Cart
{
    private readonly List<string> _items = new();

    public Guid Id { get; }
    public string CustomerId { get; }

    public IReadOnlyCollection<string> Items => _items.AsReadOnly();

    public Cart(Guid id, string customerId)
    {
        Id = id;
        CustomerId = customerId;
    }

    public void AddItem(string sku) => _items.Add(sku);
}
