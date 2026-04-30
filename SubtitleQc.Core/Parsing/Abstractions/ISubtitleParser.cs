using System.Collections.Generic;
using SubtitleQc.Core.Models;

namespace SubtitleQc.Core.Parsing.Abstractions;

/// <summary>
/// Format-specific reader that converts raw text into the canonical
/// <see cref="Cue"/> data model. Adding a new format means adding a new
/// implementation, never modifying the rule engine (OCP).
/// </summary>
public interface ISubtitleParser
{
    string FormatName { get; }

    IReadOnlyList<Cue> Parse(string content);
}
