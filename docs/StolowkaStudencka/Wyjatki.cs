namespace StolowkaStudencka;

public sealed class BlednyNumerZamowieniaException(string komunikat) : Exception(komunikat);

public sealed class NiedozwolonaOperacjaException(string komunikat) : Exception(komunikat);
