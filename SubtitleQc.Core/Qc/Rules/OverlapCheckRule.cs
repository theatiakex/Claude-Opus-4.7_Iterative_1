using System.Collections.Generic;
using System.Linq;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Qc.Abstractions;

namespace SubtitleQc.Core.Qc.Rules;

/// <summary>
/// Inter-cue rule. A cue fails when its start time is strictly before the
/// end time of any earlier cue (in chronological order). Adjacency where
/// next.Start == previous.End is treated as non-overlapping.
/// </summary>
public sealed class OverlapCheckRule : IQcRule
{
    public string Name => "OverlapCheck";

    public IEnumerable<QcResult> Evaluate(IReadOnlyList<Cue> cues)
    {
        IReadOnlyList<Cue> ordered = OrderChronologically(cues);
        return EvaluateOrdered(ordered);
    }

    private IEnumerable<QcResult> EvaluateOrdered(IReadOnlyList<Cue> ordered)
    {
        for (int i = 0; i < ordered.Count; i++)
        {
            yield return EvaluateAt(ordered, i);
        }
    }

    private QcResult EvaluateAt(IReadOnlyList<Cue> ordered, int index)
    {
        Cue current = ordered[index];
        for (int j = 0; j < index; j++)
        {
            Cue prior = ordered[j];
            if (current.Start < prior.End)
            {
                return new QcResult(current.Id, Name, QcStatus.Failed,
                    $"Cue {current.Id} overlaps cue {prior.Id}.");
            }
        }
        return new QcResult(current.Id, Name, QcStatus.Passed,
            "No overlap with prior cues.");
    }

    private static IReadOnlyList<Cue> OrderChronologically(IReadOnlyList<Cue> cues)
    {
        return cues.OrderBy(c => c.Start).ToArray();
    }
}
