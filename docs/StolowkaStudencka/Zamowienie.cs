namespace StolowkaStudencka;

/// Kontekst wzorca Stan. Deleguje operacje do aktualnego stanu.
public sealed class Zamowienie
{
    private StanZamowienia _stan;

    public Zamowienie(string numer)
    {
        if (string.IsNullOrWhiteSpace(numer))
        {
            throw new ArgumentException("Numer zamówienia jest wymagany.", nameof(numer));
        }

        Numer = numer;
        _stan = new Oplacone();
    }

    public string Numer { get; }

    public string NazwaStanu => _stan.Nazwa;

    public void RozpocznijPrzygotowanie() => _stan.RozpocznijPrzygotowanie(this);

    public void OznaczJakoGotowe() => _stan.OznaczJakoGotowe(this);

    public void OznaczJakoNiedostepne() => _stan.OznaczJakoNiedostepne(this);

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
