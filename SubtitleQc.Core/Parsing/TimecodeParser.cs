using System;
using System.Globalization;

namespace SubtitleQc.Core.Parsing;

/// <summary>
/// Parses HH:MM:SS,fff (SRT) and HH:MM:SS.fff (WebVTT) timestamp tokens.
/// Kept format-tolerant so both parsers can share a single implementation
/// rather than diverging on punctuation handling alone.
/// </summary>
internal static class TimecodeParser
{
    public static TimeSpan Parse(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        string normalised = token.Trim().Replace(',', '.');
        if (TimeSpan.TryParseExact(normalised, GetFormats(), CultureInfo.InvariantCulture, out TimeSpan parsed))
        {
            return parsed;
        }
        throw new FormatException($"Unsupported timecode token: '{token}'.");
    }

    private static string[] GetFormats()
    {
        return new[]
        {
            @"hh\:mm\:ss\.fff",
            @"h\:mm\:ss\.fff",
            @"mm\:ss\.fff"
        };
    }
}
