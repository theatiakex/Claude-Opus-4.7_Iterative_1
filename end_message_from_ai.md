## Iteration 1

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



## Iteration 2

Iteration 2 complete. All 13 existing tests still pass on first attempt — no regression in the engine or rules.

What was added
Two new files in SubtitleQc.Core/Parsing/. Nothing else changed (engine, rules, models, existing parsers are byte-for-byte identical → OCP honoured).

TtmlTimeParser.cs – TTML's two time grammars handled in one place

Clock-time (HH:MM:SS.fff) is delegated to the existing TimecodeParser so SRT/WebVTT and TTML share a single source of truth for that grammar.
Offset-time (1.5s, 250ms, 2m, 2h) is parsed locally.
Frame/tick variants are out of scope (they require an external frame-rate context that the current data model does not yet carry — documented in the file header).
TtmlParser.cs – implements ISubtitleParser, produces canonical Cue instances

Namespace-agnostic element matching (compares LocalName) so the standard TTML namespace and profile-specific namespaces (IMSC1, EBU-TT, SMPTE-TT, …) all work without per-flavour branching.
Each <p> becomes one Cue. Lines are split by walking child nodes and treating <br/> as a line boundary; nested <span>/styling elements contribute their text content to the current line via XElement.Value.
Cue id resolution prefers xml:id, falls back to a sequential index, satisfying Cue's non-empty-id invariant.
Paragraphs missing begin or end are skipped (defensive against malformed/decorative <p> content).
How it integrates with the existing pipeline
ISubtitleParser parser = new TtmlParser();          // OCP: new format, no engine edits
IReadOnlyList<Cue> cues = parser.Parse(ttmlSource); // canonical model
QcReport report = engine.Evaluate(cues);            // identical engine, identical rules
The acceptance criteria from iteration_2.md map 1:1:

"A new parser class TtmlParser must be implemented" → SubtitleQc.Core/Parsing/TtmlParser.cs.
"must integrate with the existing RuleEngine" → emits the same Cue type the engine already consumes; no engine changes.
"The existing QC Rules … must now seamlessly validate TTML files" → satisfied automatically because rules operate only on Cue, not on format.
"Ensure all existing tests pass without modifying the core Rule Engine logic." → confirmed: 13/13 green, no rule/engine file modified.
Constraints respected
Only standard .NET libraries (System.Xml.Linq).
One class per file, every method ≤ 20 lines (helpers used to keep ExtractLines/AppendNode/etc. small).
Existing tests, rule engine, and rule classes are untouched.
New telemetry row appended:

test_metrics.jsonl
Lines 1-2
{"project_iteration": 1, "attempt": 1, "timestamp": "2026-04-30T14:11:33+02:00", "build_successful": true, "total_tests": 13, "passed": 13, "failed": 0, "pass_rate_percentage": 100.0}
{"project_iteration": 2, "attempt": 1, "timestamp": "2026-04-30T14:25:04+02:00", "build_successful": true, "total_tests": 13, "passed": 13, "failed": 0, "pass_rate_percentage": 100.0}