namespace StolowkaStudencka;

/// <summary>
/// Bazowy stan zamówienia we wzorcu Stan. Domyślnie każda operacja jest odrzucana,
/// a konkretne stany nadpisują tylko operacje w nich dozwolone.
/// </summary>
internal abstract class StanZamowienia
{
    /// <summary>Czytelna nazwa stanu.</summary>
    public abstract string Nazwa { get; }

    /// <summary>Rozpoczyna przygotowanie zamówienia.</summary>
    /// <param name="z">Zamówienie, którego dotyczy operacja.</param>
    public virtual void RozpocznijPrzygotowanie(Zamowienie z) => Odrzuc(nameof(RozpocznijPrzygotowanie));

    /// <summary>Oznacza zamówienie jako gotowe do odbioru.</summary>
    /// <param name="z">Zamówienie, którego dotyczy operacja.</param>
    public virtual void OznaczJakoGotowe(Zamowienie z) => Odrzuc(nameof(OznaczJakoGotowe));

    /// <summary>Oznacza zamówienie jako niedostępne.</summary>
    /// <param name="z">Zamówienie, którego dotyczy operacja.</param>
    public virtual void OznaczJakoNiedostepne(Zamowienie z) => Odrzuc(nameof(OznaczJakoNiedostepne));

    /// <summary>Wydaje zamówienie klientowi.</summary>
    /// <param name="z">Zamówienie, którego dotyczy operacja.</param>
    public virtual void Wydaj(Zamowienie z) => Odrzuc(nameof(Wydaj));

    /// <summary>Odrzuca operację niedozwoloną w tym stanie.</summary>
    /// <param name="operacja">Nazwa odrzucanej operacji.</param>
    /// <exception cref="NiedozwolonaOperacjaException">Zawsze.</exception>
    protected void Odrzuc(string operacja) =>
        throw new NiedozwolonaOperacjaException($"Operacja '{operacja}' jest niedozwolona w stanie '{Nazwa}'.");
}
