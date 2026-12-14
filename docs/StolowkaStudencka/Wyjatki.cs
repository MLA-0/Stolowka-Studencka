namespace StolowkaStudencka;

/// <summary>
/// Wyjątek zgłaszany, gdy numer przedstawiony przy wydaniu nie zgadza się z numerem zamówienia.
/// </summary>
/// <param name="komunikat">Opis błędu.</param>
public sealed class BlednyNumerZamowieniaException(string komunikat) : Exception(komunikat);

/// <summary>
/// Wyjątek zgłaszany, gdy operacja nie jest dozwolona w aktualnym stanie zamówienia.
/// </summary>
/// <param name="komunikat">Opis błędu, zawierający nazwę operacji i stanu.</param>
public sealed class NiedozwolonaOperacjaException(string komunikat) : Exception(komunikat);
