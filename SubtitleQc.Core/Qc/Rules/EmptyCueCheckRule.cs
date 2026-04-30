using System.Collections.Generic;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Qc.Abstractions;

namespace SubtitleQc.Core.Qc.Rules;

/// <summary>
/// Fails any cue whose textual payload is empty after collapsing
/// whitespace and ignoring line breaks.
/// </summary>
public sealed class EmptyCueCheckRule : IQcRule
{
    public string Name => "EmptyCueCheck";

    public IEnumerable<QcResult> Evaluate(IReadOnlyList<Cue> cues)
    {
        foreach (Cue cue in cues)
        {
            yield return EvaluateSingle(cue);
        }
    }

    private QcResult EvaluateSingle(Cue cue)
    {
        if (HasMeaningfulText(cue))
        {
            return new QcResult(cue.Id, Name, QcStatus.Passed,
                "Cue contains visible text.");
        }
        return new QcResult(cue.Id, Name, QcStatus.Failed,
            "Cue text is empty or whitespace-only.");
    }

    private static bool HasMeaningfulText(Cue cue)
    {
        foreach (string line in cue.Lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                return true;
            }
        }
        return false;
    }
}
