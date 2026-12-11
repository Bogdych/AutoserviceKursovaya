namespace AutoService.BLL;

// Единое место, где задана валюта программы
public static class Currency
{
    public const string Symbol = "руб.";   // белорусский рубль

    public static string Format(decimal value) => value.ToString("N2") + " " + Symbol;
}