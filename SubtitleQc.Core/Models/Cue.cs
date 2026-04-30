using System;
using System.Collections.Generic;
using System.Linq;

namespace SubtitleQc.Core.Models;

/// <summary>
/// Format-agnostic representation of a single subtitle cue.
/// Acts as the canonical internal data model that decouples parsing
/// from the rule engine, satisfying SRP and DIP at the boundary.
/// </summary>
/// <remarks>
/// <see cref="StartFrame"/> is an optional integration point for
/// rules that require frame-accurate alignment with external sources
/// (e.g., shot change detection). It is nullable so that formats and
/// pipelines without frame metadata remain valid; rules that depend on
/// it must treat <c>null</c> as "not applicable" rather than fail.
/// </remarks>
public sealed class Cue
{
    public string Id { get; }

    public TimeSpan Start { get; }

    public TimeSpan End { get; }

    public IReadOnlyList<string> Lines { get; }

    public int? StartFrame { get; }

    public TimeSpan Duration => End - Start;

    public Cue(
        string id,
        TimeSpan start,
        TimeSpan end,
        IReadOnlyList<string> lines,
        int? startFrame = null)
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
        StartFrame = startFrame;
    }
}
