using System.Collections.Generic;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Qc.Abstractions;

namespace SubtitleQc.Core.Qc.Rules;

/// <summary>
/// Fails any cue whose line count strictly exceeds the configured threshold.
/// </summary>
public sealed class MaxLinesRule : IQcRule
{
    private readonly int _threshold;

    public MaxLinesRule(int threshold)
    {
        _threshold = threshold;
    }

    public string Name => "MaxLines";

    public IEnumerable<QcResult> Evaluate(IReadOnlyList<Cue> cues)
    {
        foreach (Cue cue in cues)
        {
            yield return EvaluateSingle(cue);
        }
    }

    private QcResult EvaluateSingle(Cue cue)
    {
        int actual = cue.Lines.Count;
        if (actual > _threshold)
        {
            return new QcResult(cue.Id, Name, QcStatus.Failed,
                $"Cue has {actual} lines; max allowed is {_threshold}.");
        }
        return new QcResult(cue.Id, Name, QcStatus.Passed,
            $"Cue has {actual} lines (within {_threshold}).");
    }
}
