namespace CopilotDemo.Models;

internal sealed class Order
{
    private readonly List<OrderItem> _items = [];

    public IReadOnlyList<OrderItem> Items => _items;

    public decimal Total => _items.Sum(i => i.LineTotal);

    public void AddItem(OrderItem item) => _items.Add(item);
}
