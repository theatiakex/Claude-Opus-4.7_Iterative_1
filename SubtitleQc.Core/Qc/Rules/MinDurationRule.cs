using System;
using System.Collections.Generic;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Qc.Abstractions;

namespace SubtitleQc.Core.Qc.Rules;

/// <summary>
/// Fails any cue displayed for less than the configured minimum duration.
/// A duration exactly at the threshold is considered acceptable.
/// </summary>
public sealed class MinDurationRule : IQcRule
{
    private readonly TimeSpan _threshold;

    public MinDurationRule(TimeSpan threshold)
    {
        _threshold = threshold;
    }

    public string Name => "MinDuration";

    public IEnumerable<QcResult> Evaluate(IReadOnlyList<Cue> cues)
    {
        foreach (Cue cue in cues)
        {
            yield return EvaluateSingle(cue);
        }
    }

    private QcResult EvaluateSingle(Cue cue)
    {
        if (cue.Duration < _threshold)
        {
            return new QcResult(cue.Id, Name, QcStatus.Failed,
                $"Cue duration {cue.Duration} is below minimum {_threshold}.");
        }
        return new QcResult(cue.Id, Name, QcStatus.Passed,
            $"Cue duration {cue.Duration} meets minimum {_threshold}.");
    }
}
