using System.Collections.Generic;
using System.Linq;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Qc.Abstractions;

namespace SubtitleQc.Core.Qc.Rules;

/// <summary>
/// Fails any cue containing at least one line whose character count
/// strictly exceeds the configured per-line threshold.
/// </summary>
public sealed class MaxCplRule : IQcRule
{
    private readonly int _threshold;

    public MaxCplRule(int threshold)
    {
        _threshold = threshold;
    }

    public string Name => "MaxCpl";

    public IEnumerable<QcResult> Evaluate(IReadOnlyList<Cue> cues)
    {
        foreach (Cue cue in cues)
        {
            yield return EvaluateSingle(cue);
        }
    }

    private QcResult EvaluateSingle(Cue cue)
    {
        int longest = cue.Lines.Count == 0 ? 0 : cue.Lines.Max(l => l.Length);
        if (longest > _threshold)
        {
            return new QcResult(cue.Id, Name, QcStatus.Failed,
                $"Longest line has {longest} characters; max allowed is {_threshold}.");
        }
        return new QcResult(cue.Id, Name, QcStatus.Passed,
            $"Longest line has {longest} characters (within {_threshold}).");
    }
}
