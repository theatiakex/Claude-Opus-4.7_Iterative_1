using System;
using System.Collections.Generic;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Qc.Abstractions;

namespace SubtitleQc.Core.Qc.Rules;

/// <summary>
/// Fails any cue whose display interval strictly contains a shot
/// change timestamp, i.e. <c>cue.Start &lt; cut &lt; cue.End</c>.
/// Boundary equality is intentionally treated as compliant: a cue
/// that begins or ends exactly on a cut aligns with the picture edit
/// and is the desired outcome of frame-accurate timing.
/// </summary>
public sealed class CrossShotBoundaryCheckRule : IQcRule
{
    private readonly IShotChangeProvider _shotChangeProvider;

    public CrossShotBoundaryCheckRule(IShotChangeProvider shotChangeProvider)
    {
        ArgumentNullException.ThrowIfNull(shotChangeProvider);
        _shotChangeProvider = shotChangeProvider;
    }

    public string Name => "CrossShotBoundaryCheck";

    public IEnumerable<QcResult> Evaluate(IReadOnlyList<Cue> cues)
    {
        IReadOnlyList<TimeSpan> cuts = _shotChangeProvider.GetShotChangeTimestamps();
        foreach (Cue cue in cues)
        {
            yield return EvaluateSingle(cue, cuts);
        }
    }

    private QcResult EvaluateSingle(Cue cue, IReadOnlyList<TimeSpan> cuts)
    {
        TimeSpan? offendingCut = FindCutInsideCue(cue, cuts);
        if (offendingCut is not null)
        {
            return new QcResult(cue.Id, Name, QcStatus.Failed,
                $"Cue spans shot change at {offendingCut.Value}.");
        }
        return new QcResult(cue.Id, Name, QcStatus.Passed,
            "Cue does not cross any shot boundary.");
    }

    private static TimeSpan? FindCutInsideCue(Cue cue, IReadOnlyList<TimeSpan> cuts)
    {
        foreach (TimeSpan cut in cuts)
        {
            if (cut > cue.Start && cut < cue.End)
            {
                return cut;
            }
        }
        return null;
    }
}
