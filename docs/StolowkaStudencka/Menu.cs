namespace StolowkaStudencka;

/// <summary>
/// Reprezentacja pojedynczego dania dostępnego w menu stołówki.
/// </summary>
/// <param name="Name">Unikalna nazwa dania.</param>
/// <param name="Price">Cena dania.</param>
/// <param name="IsAvailable">Wskazuje, czy danie może być obecnie zamówione.</param>
public sealed record MenuItem(string Name, decimal Price, bool IsAvailable = true);

/// <summary>
/// Zarządza elementami menu stołówki, obliczaniem ceny zamówień i potwierdzaniem zamówień.
/// </summary>
public sealed class Menu
{
    private readonly Dictionary<string, MenuItem> _items = new();

    /// <summary>
    /// Dodaj danie do menu.
    /// </summary>
    /// <param name="item">Pojedyncze danie do dodania.</param>
    public void AddItem(MenuItem item) => _items[item.Name] = item;

    /// <summary>
    /// Oblicza całkowitą cenę dla wybranych dań.
    /// </summary>
    /// <param name="selectedItems">Kolekcja nazw dań wybranych przez klienta.</param>
    /// <returns>Suma cen wszystkich wybranych dań.</returns>
    public decimal CalculateOrderTotal(IEnumerable<string> selectedItems) =>
        selectedItems.Sum(name => _items[name].Price);

    /// <summary>
    /// Potwierdza zamówienie, obliczając jego całkowitą cenę i tworząc instancję zapłaconego zamówienia.
    /// </summary>
    /// <param name="orderNumber">Unikalny numer zamówienia.</param>
    /// <param name="selectedItems">Kolekcja nazw dań wybranych przez klienta.</param>
    /// <returns>Krotka zawierająca utworzone <see cref="Zamowienie"/> i jego całkowitą cenę.</returns>
    public (Zamowienie Order, decimal Total) ConfirmOrder(
        string orderNumber,
        IEnumerable<string> selectedItems)
    {
        decimal total = CalculateOrderTotal(selectedItems);
        var order = new Zamowienie(orderNumber);
        return (order, total);
    }
}