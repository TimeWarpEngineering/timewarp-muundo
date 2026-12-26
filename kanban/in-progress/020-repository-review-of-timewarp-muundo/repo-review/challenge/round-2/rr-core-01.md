# RR-core-01 by gpt-6.3-astra (reviewer-codex)

RR-core-01 Revise

**Corrected claim.** Violation. A project reference whose target is outside the project set can escape correct conformance checking. The target’s outgoing project references are absent, and the incoming edge is checked using an unverified file stem. Conformance can pass despite incomplete coverage.

**Evidence.** `project-set-reader.cs:146` skips property-containing paths. `solution-reader.cs:144-154` retains edges with literal file stems. The repository’s `timewarp-muundo-conformance.csproj:16-17` produces this case. `solution-conformance.cs:134-137,185-188` substitutes the stem for the missing assembly mapping, while `solution-conformance.check.cs:360-364` binds the actual assembly names.

**Counterexample.** Round 1 overstates that every such edge is unjudged. `solution-conformance.cs:74-89` submits every mapped edge to Ramani. When the model binds the fallback stem, Ramani can judge and refuse that edge. The missing target’s outgoing references remain unread.

**Remedy.** Report each out-of-set project edge with its declaring file and line and fail conformance on incomplete coverage. Preserve property-based references whose targets are present. Test property-based project reads, unlisted targets, missing targets, and a fallback stem that matches a bound name. Keep skipped imports outside this finding.

ORACLE_RESULT: Done

Status: complete
