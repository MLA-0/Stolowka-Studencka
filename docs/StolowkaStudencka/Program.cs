using StolowkaStudencka;

var pierwsze = new Zamowienie("A-101");
Pokaz("Nowe zamówienie", pierwsze);

pierwsze.RozpocznijPrzygotowanie();
Pokaz("Rozpoczęto przygotowanie", pierwsze);

pierwsze.OznaczJakoGotowe();
Pokaz("Oznaczono jako gotowe", pierwsze);

Sprobuj("Wydanie z błędnym numerem", () => pierwsze.Wydaj("X-999"));
Sprobuj("Wydanie z poprawnym numerem", () => pierwsze.Wydaj("A-101"));
Pokaz("Po wydaniu", pierwsze);

var drugie = new Zamowienie("A-102");
Sprobuj("Wydanie nieprzygotowanego", () => drugie.Wydaj("A-102"));
Sprobuj("Oznaczenie jako niedostępne", drugie.OznaczJakoNiedostepne);
Sprobuj("Przygotowanie niedostępnego", drugie.RozpocznijPrzygotowanie);

static void Pokaz(string opis, Zamowienie zamowienie) =>
    Console.WriteLine($"{opis,-26} -> {zamowienie.NazwaStanu}");

static void Sprobuj(string opis, Action akcja)
{
    try
    {
        akcja();
        Console.WriteLine($"{opis}: OK");
    }
    catch (Exception ex) when (ex is BlednyNumerZamowieniaException or NiedozwolonaOperacjaException)
    {
        Console.WriteLine($"{opis}: {ex.Message}");
    }
}
