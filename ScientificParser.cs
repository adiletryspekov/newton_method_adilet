using System;
using System.Globalization;

public static class ScientificParser
{
    public static decimal Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new FormatException("Пустое значение.");

        text = text.Trim().ToLowerInvariant();

        // Если нет e — обычный decimal
        if (!text.Contains("e"))
            return decimal.Parse(text, CultureInfo.InvariantCulture);

        var parts = text.Split('e');
        if (parts.Length != 2)
            throw new FormatException("Некорректный формат научной нотации.");

        decimal baseValue = decimal.Parse(parts[0], CultureInfo.InvariantCulture);
        int exponent = int.Parse(parts[1], CultureInfo.InvariantCulture);

        decimal power = (decimal)Math.Pow(10, Math.Abs(exponent));

        return exponent >= 0
            ? baseValue * power
            : baseValue / power;
    }
}
