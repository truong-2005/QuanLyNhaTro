using System.Globalization;

namespace PhanMemQuanLyNhaTro.Utils;

public static class MoneyFormat
{
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    public static string Vnd(decimal value)
        => string.Format(Vi, "{0:N0} ₫", value);

    public static decimal Parse(string? s, decimal fallback = 0)
    {
        s = Guard.TrimOrEmpty(s).Replace("₫", "").Replace(",", "").Replace(".", "");
        return decimal.TryParse(s, out var v) ? v : fallback;
    }
}
