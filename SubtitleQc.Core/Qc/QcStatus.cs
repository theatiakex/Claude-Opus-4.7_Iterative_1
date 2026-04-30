namespace SubtitleQc.Core.Qc;

/// <summary>
/// Discrete outcomes produced by the rule engine for any single
/// (cue, rule) evaluation. Kept intentionally minimal so future
/// statuses (e.g., Warning) can be added without breaking callers.
/// </summary>
public enum QcStatus
{
    Passed = 0,
    Failed = 1
}
