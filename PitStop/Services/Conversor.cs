using System.Globalization;

namespace Pitstop.Services;

public static class Conversor
{
    public static bool TentarInteiro(string? texto, out int valor)
    {
        return int.TryParse((texto ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out valor);
    }

    public static bool TentarDecimal(string? texto, out decimal valor)
    {
        var normalizado = (texto ?? string.Empty).Trim().Replace(',', '.');
        return decimal.TryParse(normalizado, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
    }
}
