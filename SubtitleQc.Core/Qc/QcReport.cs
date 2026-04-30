using System;
using System.Collections.Generic;
using System.Linq;

namespace SubtitleQc.Core.Qc;

/// <summary>
/// Aggregate output of a rule-engine run. Holds the flat list of per-rule
/// results so consumers can group/filter as needed without the engine
/// committing to a single aggregation strategy.
/// </summary>
public sealed class QcReport
{
    public IReadOnlyList<QcResult> Results { get; }

    public QcReport(IEnumerable<QcResult> results)
    {
        ArgumentNullException.ThrowIfNull(results);
        Results = results.ToArray();
    }
}
