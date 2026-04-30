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


## Iteration 3

Iteration 3 complete. All 19 tests pass on the first attempt (13 from Iteration 1 + 6 new shot-change tests).

What changed
Four files added, one extended — the rule engine itself is untouched (OCP held).

Extended: SubtitleQc.Core/Models/Cue.cs

Added an optional, nullable int? StartFrame (and matching constructor parameter int? startFrame = null).
The new parameter is positioned last with a default value, so every existing 4-arg call site (Iteration 1 tests + SRT/WebVTT/TTML parsers) compiles unchanged.
null is the documented "frame metadata not available" sentinel; rules requiring frames must treat it as "rule not applicable" rather than fail.
New: SubtitleQc.Core/Qc/Abstractions/IShotChangeProvider.cs

Two-method port: GetShotChangeTimestamps() (for time-domain rules) and GetShotChangeFrames() (for frame-domain rules).
The abstraction lives in the abstractions namespace so rules depend on the interface (DIP), not on any concrete external integration. A real implementation could read EDL files, NLE APIs, ML-detected cuts, etc. without touching the engine.
New: SubtitleQc.Core/Qc/Rules/CrossShotBoundaryCheckRule.cs

Fails when cue.Start < cut < cue.End (strict inequality both sides).
Boundary equality (cue start or end exactly on a cut) is treated as compliant — that is the desired outcome of frame-accurate timing, not a violation.
Verified against all three Gherkin scenarios.
New: SubtitleQc.Core/Qc/Rules/MinFramesFromShotChangeRule.cs

Fails when min(|cue.StartFrame - cutFrame|) < thresholdFrames.
Distance is symmetric (absolute) — the spec text "starts too close to a cut" is direction-agnostic, and tying the rule to "after a cut only" would silently let pre-cut placements through. Tests confirm: 1001 vs cut 1000 (distance 1 < 2) → Failed; 1002 vs cut 1000 (distance 2 ≥ 2) → Passed.
When cue.StartFrame is null, the rule returns Passed with an explanatory message rather than failing — penalising frame-less pipelines for an inapplicable rule would be incorrect.
Iteration discipline notes
"Shot Change logic" was explicitly forbidden in earlier iterations and is now in scope; only Iteration 3 work was added.
The Iteration 1 rules and RuleEngine files were not modified.
The TTML parser's optional EndFrame and any other forward-looking attributes were not added — only StartFrame, which is what the Iteration 3 tests actually require (YAGNI).
Telemetry

test_metrics.jsonl
Lines 1-3
{"project_iteration": 1, "attempt": 1, "timestamp": "2026-04-30T14:11:33+02:00", "build_successful": true, "total_tests": 13, "passed": 13, "failed": 0, "pass_rate_percentage": 100.0}
{"project_iteration": 2, "attempt": 1, "timestamp": "2026-04-30T14:25:04+02:00", "build_successful": true, "total_tests": 13, "passed": 13, "failed": 0, "pass_rate_percentage": 100.0}
{"project_iteration": 3, "attempt": 1, "timestamp": "2026-04-30T14:42:30+02:00", "build_successful": true, "total_tests": 19, "passed": 19, "failed": 0, "pass_rate_percentage": 100.0}