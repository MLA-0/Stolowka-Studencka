namespace StolowkaStudencka;

public sealed record MenuItem(string Name, decimal Price, bool IsAvailable = true);

public sealed class Menu
{
    private readonly Dictionary<string, MenuItem> _items = new();

    public void AddItem(MenuItem item) => _items[item.Name] = item;

    public decimal CalculateOrderTotal(IEnumerable<string> selectedItems) =>
        selectedItems.Sum(name => _items[name].Price);

    public (Zamowienie Order, decimal Total) ConfirmOrder(
        string orderNumber,
        IEnumerable<string> selectedItems)
    {
        decimal total = CalculateOrderTotal(selectedItems);
        var order = new Zamowienie(orderNumber);
        return (order, total);
    }
}