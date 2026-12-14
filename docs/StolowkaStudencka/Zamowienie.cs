namespace StolowkaStudencka;

/// <summary>
/// Zamówienie w stołówce. Pełni rolę kontekstu we wzorcu Stan: deleguje operacje
/// do aktualnego stanu, który decyduje, czy są dozwolone i jakie przejście wykonać.
/// </summary>
public sealed class Zamowienie
{
    private StanZamowienia _stan;

    /// <summary>
    /// Tworzy opłacone zamówienie w stanie początkowym "Opłacone".
    /// </summary>
    /// <param name="numer">Unikalny numer zamówienia.</param>
    /// <exception cref="ArgumentException">Numer jest pusty lub składa się z samych białych znaków.</exception>
    public Zamowienie(string numer)
    {
        if (string.IsNullOrWhiteSpace(numer))
        {
            throw new ArgumentException("Numer zamówienia jest wymagany.", nameof(numer));
        }

        Numer = numer;
        _stan = new Oplacone();
    }

    /// <summary>Numer zamówienia, którym klient odbiera posiłek.</summary>
    public string Numer { get; }

    /// <summary>Czytelna nazwa aktualnego stanu zamówienia, np. "W przygotowaniu".</summary>
    public string NazwaStanu => _stan.Nazwa;

    /// <summary>
    /// Rozpoczyna przygotowanie zamówienia (stan "Opłacone" przechodzi w "W przygotowaniu").
    /// </summary>
    /// <exception cref="NiedozwolonaOperacjaException">Operacja nie jest dozwolona w aktualnym stanie.</exception>
    public void RozpocznijPrzygotowanie() => _stan.RozpocznijPrzygotowanie(this);

    /// <summary>
    /// Oznacza zamówienie jako gotowe do odbioru (stan "W przygotowaniu" przechodzi w "Gotowe do odbioru").
    /// </summary>
    /// <exception cref="NiedozwolonaOperacjaException">Operacja nie jest dozwolona w aktualnym stanie.</exception>
    public void OznaczJakoGotowe() => _stan.OznaczJakoGotowe(this);

    /// <summary>
    /// Oznacza zamówienie jako niedostępne. Możliwe ze stanów "Opłacone" i "W przygotowaniu".
    /// </summary>
    /// <exception cref="NiedozwolonaOperacjaException">Operacja nie jest dozwolona w aktualnym stanie.</exception>
    public void OznaczJakoNiedostepne() => _stan.OznaczJakoNiedostepne(this);

    /// <summary>
    /// Wydaje zamówienie klientowi po sprawdzeniu numeru (stan "Gotowe do odbioru" przechodzi w "Wydane").
    /// Numer jest weryfikowany przed sprawdzeniem stanu.
    /// </summary>
    /// <param name="podanyNumer">Numer zamówienia przedstawiony przez klienta.</param>
    /// <exception cref="BlednyNumerZamowieniaException">Podany numer nie zgadza się z numerem zamówienia.</exception>
    /// <exception cref="NiedozwolonaOperacjaException">Zamówienie nie jest w stanie "Gotowe do odbioru".</exception>
    public void Wydaj(string podanyNumer)
    {
        if (podanyNumer != Numer)
        {
            throw new BlednyNumerZamowieniaException($"Podany numer '{podanyNumer}' nie pasuje do zamówienia.");
        }

        _stan.Wydaj(this);
    }

    internal void UstawStan(StanZamowienia nowyStan) => _stan = nowyStan;
}
