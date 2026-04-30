using System;
using System.Collections.Generic;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Qc.Abstractions;

namespace SubtitleQc.Core.Qc.Rules;

/// <summary>
/// Fails any cue whose start frame is closer than <c>thresholdFrames</c>
/// to any shot change. Distance is measured symmetrically (absolute
/// difference) because a cue placed too close to a cut is problematic
/// regardless of whether it leads or trails the cut. Cues without an
/// explicit <see cref="Cue.StartFrame"/> are reported as Passed with
/// an explanatory message: the rule cannot apply without frame data,
/// and silently failing such cues would penalise pipelines that have
/// not yet adopted frame-accurate authoring.
/// </summary>
public sealed class MinFramesFromShotChangeRule : IQcRule
{
    private readonly IShotChangeProvider _shotChangeProvider;
    private readonly int _thresholdFrames;

    public MinFramesFromShotChangeRule(IShotChangeProvider shotChangeProvider, int thresholdFrames)
    {
        ArgumentNullException.ThrowIfNull(shotChangeProvider);
        _shotChangeProvider = shotChangeProvider;
        _thresholdFrames = thresholdFrames;
    }

    public string Name => "MinFramesFromShotChange";

    public IEnumerable<QcResult> Evaluate(IReadOnlyList<Cue> cues)
    {
        IReadOnlyList<int> cutFrames = _shotChangeProvider.GetShotChangeFrames();
        foreach (Cue cue in cues)
        {
            yield return EvaluateSingle(cue, cutFrames);
        }
    }

    private QcResult EvaluateSingle(Cue cue, IReadOnlyList<int> cutFrames)
    {
        if (cue.StartFrame is null)
        {
            return new QcResult(cue.Id, Name, QcStatus.Passed,
                "Cue has no frame metadata; rule not applicable.");
        }
        return Compare(cue, cue.StartFrame.Value, cutFrames);
    }

    private QcResult Compare(Cue cue, int startFrame, IReadOnlyList<int> cutFrames)
    {
        int? minDistance = MinimumDistance(startFrame, cutFrames);
        if (minDistance is not null && minDistance.Value < _thresholdFrames)
        {
            return new QcResult(cue.Id, Name, QcStatus.Failed,
                $"Cue start frame {startFrame} is {minDistance.Value} frame(s) from a cut; minimum is {_thresholdFrames}.");
        }
        return new QcResult(cue.Id, Name, QcStatus.Passed,
            $"Cue start frame {startFrame} respects the {_thresholdFrames}-frame buffer.");
    }

    private static int? MinimumDistance(int startFrame, IReadOnlyList<int> cutFrames)
    {
        int? best = null;
        foreach (int cut in cutFrames)
        {
            int distance = Math.Abs(startFrame - cut);
            if (best is null || distance < best.Value)
            {
                best = distance;
            }
        }
        return best;
    }
}
