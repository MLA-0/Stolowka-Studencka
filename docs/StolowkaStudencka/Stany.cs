namespace StolowkaStudencka;

internal sealed class Oplacone : StanZamowienia
{
    public override string Nazwa => "Opłacone";

    public override void RozpocznijPrzygotowanie(Zamowienie z) => z.UstawStan(new WPrzygotowaniu());

    public override void OznaczJakoNiedostepne(Zamowienie z) => z.UstawStan(new Niedostepne());
}

internal sealed class WPrzygotowaniu : StanZamowienia
{
    public override string Nazwa => "W przygotowaniu";

    public override void OznaczJakoGotowe(Zamowienie z) => z.UstawStan(new GotoweDoOdbioru());

    public override void OznaczJakoNiedostepne(Zamowienie z) => z.UstawStan(new Niedostepne());
}

internal sealed class GotoweDoOdbioru : StanZamowienia
{
    public override string Nazwa => "Gotowe do odbioru";

    public override void Wydaj(Zamowienie z) => z.UstawStan(new Wydane());
}

internal sealed class Niedostepne : StanZamowienia
{
    public override string Nazwa => "Niedostępne";
}

internal sealed class Wydane : StanZamowienia
{
    public override string Nazwa => "Wydane";
}
