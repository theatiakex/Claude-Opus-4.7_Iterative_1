using System;
using System.Collections.Generic;
using System.Linq;
using SubtitleQc.Core.Models;
using SubtitleQc.Core.Qc.Abstractions;

namespace SubtitleQc.Core.Qc;

/// <summary>
/// Orchestrates evaluation of a configured set of rules against the
/// canonical cue collection. The engine is intentionally agnostic of
/// individual rule semantics; all logic lives in <see cref="IQcRule"/>
/// implementations to honour OCP.
/// </summary>
public sealed class RuleEngine
{
    private readonly IReadOnlyList<IQcRule> _rules;

    public RuleEngine(IEnumerable<IQcRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _rules = rules.ToArray();
    }

    public QcReport Evaluate(IEnumerable<Cue> cues)
    {
        ArgumentNullException.ThrowIfNull(cues);
        IReadOnlyList<Cue> cueList = cues.ToArray();
        List<QcResult> aggregated = CollectResults(cueList);
        return new QcReport(aggregated);
    }

    private List<QcResult> CollectResults(IReadOnlyList<Cue> cues)
    {
        var aggregated = new List<QcResult>();
        foreach (IQcRule rule in _rules)
        {
            aggregated.AddRange(rule.Evaluate(cues));
        }
        return aggregated;
    }
}
