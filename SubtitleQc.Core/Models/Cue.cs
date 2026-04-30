using System;
using System.Collections.Generic;
using System.Linq;

namespace SubtitleQc.Core.Models;

/// <summary>
/// Format-agnostic representation of a single subtitle cue.
/// Acts as the canonical internal data model that decouples parsing
/// from the rule engine, satisfying SRP and DIP at the boundary.
/// </summary>
public sealed class Cue
{
    public string Id { get; }

    public TimeSpan Start { get; }

    public TimeSpan End { get; }

    public IReadOnlyList<string> Lines { get; }

    public TimeSpan Duration => End - Start;

    public Cue(string id, TimeSpan start, TimeSpan end, IReadOnlyList<string> lines)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(lines);
        if (end < start)
        {
            throw new ArgumentException("Cue end must be greater than or equal to start.", nameof(end));
        }

        Id = id;
        Start = start;
        End = end;
        Lines = lines.ToArray();
    }
}
