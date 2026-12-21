using System;
using System.Collections.Generic;
using System.Text;

namespace IceAge;

static class ExtensionMethods
{
    public static string ToCompactString(this long value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);

        if (value <= 999)
            return value.ToString();

        // I doubt any number higher than billion would be used.
        string[] suffixes = ["K", "M", "B", "T", "Q", "S"];
        long unit = 1000;
        int index = 0;

        while (value / unit >= 1000)
        {
            unit *= 1000;
            index++;
        }

        long whole = value / unit;

        decimal shortened = whole < 10
            ? value / (unit / 10) / 10m
            : whole;

        return $"{shortened:0.#}{suffixes[index]}";
    }
}
