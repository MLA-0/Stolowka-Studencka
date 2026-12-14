#nullable enable

using System;
using StolowkaStudencka;
using Xunit;

namespace StolowkaStudencka.Tests;

/// <summary>
/// Testy funkcjonalne przypadku użycia UC3 „Realizacja zamówienia”
/// (docs/przypadki uzycia.md) wraz z następnym krokiem procesu z diagramu
/// przypadków użycia: „Odbiór zamówienia” → «include» „Weryfikacja numeru
/// i wydanie zamówienia”.
///
/// Testy sprawdzają cały scenariusz z perspektywy użytkowników systemu
/// (klient, pracownik stołówki), korzystając wyłącznie z publicznego API.
/// </summary>
public class RealizacjaZamowieniaFunkcjonalneTests
{
    private const string NumerZamowienia = "A-201";

    /// <summary>
    /// Warunek wstępny UC3: zamówienie ma status „Opłacone”.
    /// Klient składa zamówienie z menu (UC1); ConfirmOrder zwraca
    /// zamówienie w stanie „Opłacone” (płatność UC2 nie jest jeszcze
    /// zaimplementowana).
    /// </summary>
    private static Zamowienie KlientSkladaOplaconeZamowienie()
    {
        var menu = new Menu();
        menu.AddItem(new MenuItem("Zupa pomidorowa", 8.50m));
        menu.AddItem(new MenuItem("Kotlet schabowy", 19.00m));

        var (zamowienie, kwota) = menu.ConfirmOrder(
            NumerZamowienia, ["Zupa pomidorowa", "Kotlet schabowy"]);

        Assert.Equal(27.50m, kwota);
        Assert.Equal("Opłacone", zamowienie.NazwaStanu);
        return zamowienie;
    }

    [Fact]
    public void UC3_ScenariuszGlowny_OdOplaceniaDoWydaniaKlientowi()
    {
        // Warunek wstępny: zamówienie ma status „Opłacone”.
        var zamowienie = KlientSkladaOplaconeZamowienie();

        // Kroki 2–3: pracownik przyjmuje zamówienie do realizacji,
        // system ustawia status „W przygotowaniu”.
        zamowienie.RozpocznijPrzygotowanie();
        Assert.Equal("W przygotowaniu", zamowienie.NazwaStanu);

        // Kroki 4–6: pracownik przygotowuje posiłek i oznacza zamówienie
        // jako gotowe, system ustawia status „Gotowe do odbioru”.
        zamowienie.OznaczJakoGotowe();

        // Warunek końcowy UC3: klient widzi informację o gotowości.
        Assert.Equal("Gotowe do odbioru", zamowienie.NazwaStanu);

        // Następny krok procesu: klient zgłasza się po odbiór, pracownik
        // weryfikuje numer i wydaje zamówienie.
        zamowienie.Wydaj(NumerZamowienia);
        Assert.Equal("Wydane", zamowienie.NazwaStanu);
    }

    [Fact]
    public void Odbior_KlientPodajeBlednyNumer_ZamowienieNieZostajeWydane_APoPodaniuPoprawnegoTak()
    {
        // Arrange: zamówienie przeszło całe UC3 i czeka na odbiór.
        var zamowienie = KlientSkladaOplaconeZamowienie();
        zamowienie.RozpocznijPrzygotowanie();
        zamowienie.OznaczJakoGotowe();

        // Act 1: klient podaje błędny numer.
        var wyjatek = Record.Exception(() => zamowienie.Wydaj("X-999"));

        // Assert 1: wydanie odrzucone, zamówienie dalej czeka na odbiór.
        Assert.IsType<BlednyNumerZamowieniaException>(wyjatek);
        Assert.Equal("Gotowe do odbioru", zamowienie.NazwaStanu);

        // Act 2 + Assert 2: klient podaje poprawny numer i odbiera zamówienie.
        zamowienie.Wydaj(NumerZamowienia);
        Assert.Equal("Wydane", zamowienie.NazwaStanu);
    }

    [Fact]
    public void UC3_PracownikNieMozePominacPrzygotowania_OznaczenieJakoGotoweIWydanieSaOdrzucane()
    {
        // Arrange: nowe opłacone zamówienie, którego nikt nie przyjął.
        var zamowienie = KlientSkladaOplaconeZamowienie();

        // Act: próba pominięcia kroków 2–3 scenariusza.
        var probaGotowe = Record.Exception(zamowienie.OznaczJakoGotowe);
        var probaWydania = Record.Exception(() => zamowienie.Wydaj(NumerZamowienia));

        // Assert: obie operacje odrzucone, status bez zmian.
        Assert.IsType<NiedozwolonaOperacjaException>(probaGotowe);
        Assert.IsType<NiedozwolonaOperacjaException>(probaWydania);
        Assert.Equal("Opłacone", zamowienie.NazwaStanu);
    }

    [Fact]
    public void UC3_ZamowienieWydaneNieMozeZostacWydanePonownie()
    {
        // Arrange: pełny scenariusz zakończony wydaniem.
        var zamowienie = KlientSkladaOplaconeZamowienie();
        zamowienie.RozpocznijPrzygotowanie();
        zamowienie.OznaczJakoGotowe();
        zamowienie.Wydaj(NumerZamowienia);

        // Act: ponowna próba odbioru tego samego zamówienia.
        var wyjatek = Record.Exception(() => zamowienie.Wydaj(NumerZamowienia));

        // Assert
        Assert.IsType<NiedozwolonaOperacjaException>(wyjatek);
        Assert.Equal("Wydane", zamowienie.NazwaStanu);
    }
}
