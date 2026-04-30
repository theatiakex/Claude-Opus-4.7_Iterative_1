using System;

namespace SubtitleQc.Core.Qc;

/// <summary>
/// Traceable record of a single rule evaluation against a cue.
/// Designed to be JSON-serializable (only primitive/string state)
/// to comply with the data-handling constraint.
/// </summary>
public sealed class QcResult
{
    public string CueId { get; }

    public string RuleName { get; }

    public QcStatus Status { get; }

    public string Message { get; }

    public QcResult(string cueId, string ruleName, QcStatus status, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cueId);
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleName);
        ArgumentNullException.ThrowIfNull(message);

        CueId = cueId;
        RuleName = ruleName;
        Status = status;
        Message = message;
    }
}
