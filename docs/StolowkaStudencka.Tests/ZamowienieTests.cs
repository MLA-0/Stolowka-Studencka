#nullable enable

using System;
using StolowkaStudencka;
using Xunit;

namespace StolowkaStudencka.Tests;

public class ZmianaStanuZamowieniaTests
{
    private const string Numer = "A-101";

    [Fact]
    public void Konstruktor_UstawiaStanOplacone()
    {
        // Arrange
        const string numer = Numer;

        // Act
        var zamowienie = new Zamowienie(numer);

        // Assert
        Assert.Equal("Opłacone", zamowienie.NazwaStanu);
    }

    [Fact]
    public void RozpocznijPrzygotowanie_GdyOplacone_UstawiaStanWPrzygotowaniu()
    {
        // Arrange
        var zamowienie = new Zamowienie(Numer);

        // Act
        zamowienie.RozpocznijPrzygotowanie();

        // Assert
        Assert.Equal("W przygotowaniu", zamowienie.NazwaStanu);
    }

    [Fact]
    public void OznaczJakoGotowe_GdyWPrzygotowaniu_UstawiaStanGotoweDoOdbioru()
    {
        // Arrange
        var zamowienie = new Zamowienie(Numer);
        zamowienie.RozpocznijPrzygotowanie();

        // Act
        zamowienie.OznaczJakoGotowe();

        // Assert
        Assert.Equal("Gotowe do odbioru", zamowienie.NazwaStanu);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OznaczJakoNiedostepne_GdyOplaconeLubWPrzygotowaniu_UstawiaStanNiedostepne(
        bool rozpocznijPrzygotowanie)
    {
        // Arrange
        var zamowienie = new Zamowienie(Numer);
        if (rozpocznijPrzygotowanie)
        {
            zamowienie.RozpocznijPrzygotowanie();
        }

        // Act
        zamowienie.OznaczJakoNiedostepne();

        // Assert
        Assert.Equal("Niedostępne", zamowienie.NazwaStanu);
    }

    [Fact]
    public void Wydaj_GdyGotoweINumerPoprawny_UstawiaStanWydane()
    {
        // Arrange
        var zamowienie = new Zamowienie(Numer);
        zamowienie.RozpocznijPrzygotowanie();
        zamowienie.OznaczJakoGotowe();

        // Act
        zamowienie.Wydaj(Numer);

        // Assert
        Assert.Equal("Wydane", zamowienie.NazwaStanu);
    }

    [Fact]
    public void Wydaj_GdyTylkoOplacone_OdrzucaOperacjeNieZmieniajacStanu()
    {
        // Arrange
        var zamowienie = new Zamowienie(Numer);

        // Act
        var wyjatek = Record.Exception(() => zamowienie.Wydaj(Numer));

        // Assert
        Assert.IsType<NiedozwolonaOperacjaException>(wyjatek);
        Assert.Equal("Opłacone", zamowienie.NazwaStanu);
    }

    [Fact]
    public void RozpocznijPrzygotowanie_GdyNiedostepne_OdrzucaOperacjeNieZmieniajacStanu()
    {
        // Arrange
        var zamowienie = new Zamowienie(Numer);
        zamowienie.OznaczJakoNiedostepne();

        // Act
        var wyjatek = Record.Exception(zamowienie.RozpocznijPrzygotowanie);

        // Assert
        Assert.IsType<NiedozwolonaOperacjaException>(wyjatek);
        Assert.Equal("Niedostępne", zamowienie.NazwaStanu);
    }

    [Fact]
    public void Wydaj_PoWczesniejszymWydaniu_OdrzucaOperacjeNieZmieniajacStanu()
    {
        // Arrange
        var zamowienie = new Zamowienie(Numer);
        zamowienie.RozpocznijPrzygotowanie();
        zamowienie.OznaczJakoGotowe();
        zamowienie.Wydaj(Numer);

        // Act
        var wyjatek = Record.Exception(() => zamowienie.Wydaj(Numer));

        // Assert
        Assert.IsType<NiedozwolonaOperacjaException>(wyjatek);
        Assert.Equal("Wydane", zamowienie.NazwaStanu);
    }
}

public class WalidacjaNumeruZamowieniaTests
{
    [Fact]
    public void Konstruktor_GdyNumerMaJedenZnak_ZachowujeNumer()
    {
        // Arrange
        const string numer = "A";

        // Act
        var zamowienie = new Zamowienie(numer);

        // Assert
        Assert.Equal(numer, zamowienie.Numer);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t")]
    public void Konstruktor_GdyBrakNumeru_ZglaszaArgumentException(string? numer)
    {
        // Arrange: numer testowy pochodzi z InlineData.

        // Act
        var wyjatek = Record.Exception(() => { _ = new Zamowienie(numer!); });

        // Assert
        var argumentException = Assert.IsType<ArgumentException>(wyjatek);
        Assert.Equal("numer", argumentException.ParamName);
    }

    [Theory]
    [InlineData("X-999")]
    [InlineData("a-101")]
    public void Wydaj_GdyGotoweAleNumerNiePasuje_OdrzucaWydanieNieZmieniajacStanu(
        string podanyNumer)
    {
        // Arrange
        var zamowienie = new Zamowienie("A-101");
        zamowienie.RozpocznijPrzygotowanie();
        zamowienie.OznaczJakoGotowe();

        // Act
        var wyjatek = Record.Exception(() => zamowienie.Wydaj(podanyNumer));

        // Assert
        Assert.IsType<BlednyNumerZamowieniaException>(wyjatek);
        Assert.Equal("Gotowe do odbioru", zamowienie.NazwaStanu);
    }
}
