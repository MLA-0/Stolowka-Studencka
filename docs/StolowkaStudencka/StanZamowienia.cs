namespace StolowkaStudencka;

/// Domyślnie każda operacja jest odrzucana. Konkretne stany nadpisują tylko dozwolone.
internal abstract class StanZamowienia
{
    public abstract string Nazwa { get; }

    public virtual void RozpocznijPrzygotowanie(Zamowienie z) => Odrzuc(nameof(RozpocznijPrzygotowanie));

    public virtual void OznaczJakoGotowe(Zamowienie z) => Odrzuc(nameof(OznaczJakoGotowe));

    public virtual void OznaczJakoNiedostepne(Zamowienie z) => Odrzuc(nameof(OznaczJakoNiedostepne));

    public virtual void Wydaj(Zamowienie z) => Odrzuc(nameof(Wydaj));

    protected void Odrzuc(string operacja) =>
        throw new NiedozwolonaOperacjaException($"Operacja '{operacja}' jest niedozwolona w stanie '{Nazwa}'.");
}
