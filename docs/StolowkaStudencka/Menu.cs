namespace StolowkaStudencka;

public sealed record MenuItem(string Name, decimal Price, bool IsAvailable = true);

public sealed class Menu
{
    public void AddItem(MenuItem item) { }

    public decimal CalculateOrderTotal(IEnumerable<string> selectedItems) => 0m;

    public (Zamowienie Order, decimal Total) ConfirmOrder(
        string orderNumber,
        IEnumerable<string> selectedItems) => (new Zamowienie(orderNumber), 0m);
}