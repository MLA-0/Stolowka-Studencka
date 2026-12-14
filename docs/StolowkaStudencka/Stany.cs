namespace StolowkaStudencka;

/// <summary>Stan początkowy. Dozwolone: rozpoczęcie przygotowania lub oznaczenie jako niedostępne.</summary>
internal sealed class Oplacone : StanZamowienia
{
    public override string Nazwa => "Opłacone";

    public override void RozpocznijPrzygotowanie(Zamowienie z) => z.UstawStan(new WPrzygotowaniu());

    public override void OznaczJakoNiedostepne(Zamowienie z) => z.UstawStan(new Niedostepne());
}

/// <summary>Zamówienie jest przygotowywane. Dozwolone: oznaczenie jako gotowe lub niedostępne.</summary>
internal sealed class WPrzygotowaniu : StanZamowienia
{
    public override string Nazwa => "W przygotowaniu";

    public override void OznaczJakoGotowe(Zamowienie z) => z.UstawStan(new GotoweDoOdbioru());

    public override void OznaczJakoNiedostepne(Zamowienie z) => z.UstawStan(new Niedostepne());
}

/// <summary>Zamówienie czeka na odbiór. Dozwolone: wydanie.</summary>
internal sealed class GotoweDoOdbioru : StanZamowienia
{
    public override string Nazwa => "Gotowe do odbioru";

    public override void Wydaj(Zamowienie z) => z.UstawStan(new Wydane());
}

/// <summary>Stan końcowy. Zamówienia nie da się zrealizować, żadna operacja nie jest dozwolona.</summary>
internal sealed class Niedostepne : StanZamowienia
{
    public override string Nazwa => "Niedostępne";
}

/// <summary>Stan końcowy. Zamówienie zostało wydane klientowi, żadna operacja nie jest dozwolona.</summary>
internal sealed class Wydane : StanZamowienia
{
    public override string Nazwa => "Wydane";
}
