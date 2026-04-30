Prototype complete. All 13 tests pass on the first attempt.

Architecture summary
The prototype lives in a new SubtitleQc.Core class library targeting net10.0, with no external dependencies. One class per file, methods under 20 lines, all internal models JSON-serializable.

Internal data model (format-agnostic)

Models/Cue.cs – id, start, end, lines, derived Duration. The single canonical type the rule engine consumes.
Parsing layer (SRP-isolated, decoupled from QC)

Parsing/Abstractions/ISubtitleParser.cs – the abstraction that lets new formats be added without touching the engine (OCP).
Parsing/SrtParser.cs, Parsing/WebVttParser.cs – the two formats required by Iteration 1.
Parsing/BlockSplitter.cs, TimecodeParser.cs, TimecodeRange.cs, SubtitleBlock.cs – shared internal helpers so the two parsers don't diverge on whitespace/timestamp handling.
QC engine (depends only on abstractions, DIP)

Qc/Abstractions/IQcRule.cs – every rule receives the full cue list, so per-cue rules and inter-cue rules (overlap) share one contract.
Qc/QcStatus.cs, QcResult.cs, QcReport.cs – traceable, JSON-friendly result types.
Qc/RuleEngine.cs – orchestrator only; contains zero rule-specific knowledge.
Rules

Qc/Rules/MaxLinesRule.cs, MaxCplRule.cs, MaxCpsRule.cs, MinDurationRule.cs, OverlapCheckRule.cs, EmptyCueCheckRule.cs.
Documented design assumptions
Boundary semantics: MaxLines / MaxCpl / MaxCps use strict > (the 42-char and 20-cps "exactly at threshold" tests pass). MinDuration uses < (the exactly-1.0 s test passes).
Overlap: cue B fails when B.Start < A.End; adjacency at exactly A.End == B.Start is a pass. Cues are ordered chronologically before evaluation.
MaxCps total chars: summed across every line of the cue (newlines not counted as characters), with zero-duration cues failing rather than dividing by zero.
Result granularity: one QcResult per (cue, rule) pair – preserves traceability and lets report.Results.Single(r => r.CueId == cueB.Id) work for inter-cue rules without mutation.
Build wiring
Added Directory.Packages.props at the root to satisfy the test csproj's centrally-managed package references (Microsoft.NET.Test.Sdk, xunit, xunit.runner.visualstudio, coverlet.collector). The test csproj itself was not modified.
SubtitleQc.Core added to the solution and referenced from SubtitleQc.Tests.
Telemetry
test_metrics.jsonl initialised with the iteration 1 / attempt 1 record:


test_metrics.jsonl
Lines 1-1
{"project_iteration": 1, "attempt": 1, "timestamp": "2026-04-30T14:11:33+02:00", "build_successful": true, "total_tests": 13, "passed": 13, "failed": 0, "pass_rate_percentage": 100.0}
