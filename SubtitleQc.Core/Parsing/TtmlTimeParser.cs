using System;
using System.Globalization;

namespace SubtitleQc.Core.Parsing;

/// <summary>
/// Parses TTML time expressions. TTML allows two distinct forms in
/// addition to clock-time: offset-time (e.g. "1.5s", "250ms", "2m")
/// and frame/tick variants. Clock-time is delegated to
/// <see cref="TimecodeParser"/>; offset-time is handled here so the
/// shared timecode helper stays focused on its single concern.
/// Frame/tick variants are out of scope for this iteration because they
/// require an external frame-rate context that is not yet modelled.
/// </summary>
internal static class TtmlTimeParser
{
    public static TimeSpan Parse(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        string trimmed = token.Trim();
        if (trimmed.Contains(':'))
        {
            return TimecodeParser.Parse(trimmed);
        }
        return ParseOffset(trimmed);
    }

    private static TimeSpan ParseOffset(string token)
    {
        (double value, string unit) = SplitOffset(token);
        return unit switch
        {
            "h" => TimeSpan.FromHours(value),
            "m" => TimeSpan.FromMinutes(value),
            "s" => TimeSpan.FromSeconds(value),
            "ms" => TimeSpan.FromMilliseconds(value),
            _ => throw new FormatException($"Unsupported TTML time unit in '{token}'.")
        };
    }

    private static (double value, string unit) SplitOffset(string token)
    {
        int splitIndex = FindUnitStart(token);
        if (splitIndex <= 0 || splitIndex >= token.Length)
        {
            throw new FormatException($"Unsupported TTML time expression: '{token}'.");
        }
        string numeric = token[..splitIndex];
        string unit = token[splitIndex..].ToLowerInvariant();
        double value = double.Parse(numeric, CultureInfo.InvariantCulture);
        return (value, unit);
    }

    private static int FindUnitStart(string token)
    {
        for (int i = 0; i < token.Length; i++)
        {
            char c = token[i];
            if (!char.IsDigit(c) && c != '.' && c != '-' && c != '+')
            {
                return i;
            }
        }
        return -1;
    }
}
