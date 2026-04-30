using System.Collections.Generic;
using SubtitleQc.Core.Models;

namespace SubtitleQc.Core.Qc.Abstractions;

/// <summary>
/// Contract for any QC rule. Rules receive the full cue collection so
/// inter-cue rules (e.g., overlap detection) can be expressed uniformly
/// alongside per-cue rules. The engine depends only on this abstraction
/// (DIP) which keeps it open for new rule types (OCP).
/// </summary>
public interface IQcRule
{
    string Name { get; }

    IEnumerable<QcResult> Evaluate(IReadOnlyList<Cue> cues);
}
