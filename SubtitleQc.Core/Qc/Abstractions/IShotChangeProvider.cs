using System;
using System.Collections.Generic;

namespace SubtitleQc.Core.Qc.Abstractions;

/// <summary>
/// External-data port supplying visual cut (shot change) information
/// to rules that need to align cues with the underlying picture edit.
/// Two equivalent representations are exposed because cuts are most
/// naturally expressed either as wall-clock timestamps (TTML/clock-
/// time pipelines) or as frame numbers (NLE / EDL pipelines), and the
/// rules that consume them differ in which representation they need.
/// Implementations are expected to return immutable collections sorted
/// in chronological order; rules do not assume sortedness, however.
/// </summary>
public interface IShotChangeProvider
{
    IReadOnlyList<TimeSpan> GetShotChangeTimestamps();

    IReadOnlyList<int> GetShotChangeFrames();
}
