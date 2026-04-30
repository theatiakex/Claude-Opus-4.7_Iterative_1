using System;

namespace SubtitleQc.Core.Parsing;

/// <summary>
/// Internal value type carrying a start/end pair extracted from a "-->"
/// line. Decoupled from <see cref="Models.Cue"/> because cue identity
/// is assigned by the parser, not by the timecode line itself.
/// </summary>
internal readonly struct TimecodeRange
{
    public TimeSpan Start { get; }

    public TimeSpan End { get; }

    public TimecodeRange(TimeSpan start, TimeSpan end)
    {
        Start = start;
        End = end;
    }

    public static TimecodeRange Parse(string line)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(line);
        string[] parts = line.Split("-->", 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2)
        {
            throw new FormatException($"Invalid timecode line: '{line}'.");
        }
        TimeSpan start = TimecodeParser.Parse(parts[0]);
        TimeSpan end = TimecodeParser.Parse(StripCueSettings(parts[1]));
        return new TimecodeRange(start, end);
    }

    private static string StripCueSettings(string tail)
    {
        int firstSpace = tail.TrimStart().IndexOf(' ');
        return firstSpace < 0 ? tail.Trim() : tail.Trim()[..firstSpace];
    }
}
