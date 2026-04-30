using System.Collections.Generic;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Qc.Abstractions;

namespace SubtitleQc.Core.Qc.Rules;

/// <summary>
/// Fails any cue whose character-per-second reading speed strictly
/// exceeds the configured threshold. Total characters are summed
/// across every line of the cue.
/// </summary>
public sealed class MaxCpsRule : IQcRule
{
    private readonly double _threshold;

    public MaxCpsRule(double threshold)
    {
        _threshold = threshold;
    }

    public string Name => "MaxCps";

    public IEnumerable<QcResult> Evaluate(IReadOnlyList<Cue> cues)
    {
        foreach (Cue cue in cues)
        {
            yield return EvaluateSingle(cue);
        }
    }

    private QcResult EvaluateSingle(Cue cue)
    {
        double seconds = cue.Duration.TotalSeconds;
        // A zero-duration cue cannot be measured for reading speed; treat as failed
        // to avoid divide-by-zero and to surface the malformed timing.
        if (seconds <= 0)
        {
            return new QcResult(cue.Id, Name, QcStatus.Failed,
                "Cue duration is zero or negative; reading speed cannot be measured.");
        }
        return Compare(cue, seconds);
    }

    private QcResult Compare(Cue cue, double seconds)
    {
        int totalChars = TotalCharacters(cue);
        double cps = totalChars / seconds;
        if (cps > _threshold)
        {
            return new QcResult(cue.Id, Name, QcStatus.Failed,
                $"Reading speed {cps:F2} cps exceeds {_threshold} cps.");
        }
        return new QcResult(cue.Id, Name, QcStatus.Passed,
            $"Reading speed {cps:F2} cps (within {_threshold}).");
    }

    private static int TotalCharacters(Cue cue)
    {
        int total = 0;
        foreach (string line in cue.Lines)
        {
            total += line.Length;
        }
        return total;
    }
}
