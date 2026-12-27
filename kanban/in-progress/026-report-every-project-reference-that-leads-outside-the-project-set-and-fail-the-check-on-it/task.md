# Report every project reference that leads outside the project set, and fail the check on it

## Description

The repository review found the problems below. This task fixes them together.

## Decisions

- No. The core reader does not resolve MSBuild properties. It reports the reference and fails the check.

## Checklist

- [x] **RR-core-01:** A project reference that leaves the project set is not reported, and a conformance check can pass without judging it.
- [x] **RR-roslyn-03:** The reader walks projects that are not in the project set.
- [x] **RR-core-10:** Documentation drift: missing projects, transitive read, observed graph.

## What to do

- Decide by the target of the edge, not by the text of the include. An include with a property that reaches a listed
  project must not be reported.
- In the namespace reader, report each project it walked that is not in the set. Do not skip it silently.
- Correct the Design region at `project-set-reader.cs:11-12`, then the three document lines in RR-core-10.
- Skipped imports are not part of this task.

Done when: there is a test for each case: a `.csproj` read with a property in the include, an unlisted target, a target
that is not on disk, and a file name that the model happens to bind. All four must fail the check.

The default answer to Q1 applies. If the owner says yes, the core reader also resolves literal properties here.

## Findings

### RR-core-01

- **Where:** `source/timewarp-muundo/project-set-reader.cs:146`; `source/timewarp-muundo/solution-reader.cs:142-154`;
  `source/timewarp-muundo-conformance/solution-conformance.cs:134-137` and `:185-188`
- **Fix:** put every project edge whose target is outside the set on the result, with its file and line, and fail
  conformance on it. An include that contains a property but reaches a listed project must not be reported.

### RR-roslyn-03

- **Where:** `source/timewarp-muundo-roslyn/namespace-reader.cs:64-70` and `:88-92`
- **Fix:** RR-core-01 removes the known trigger. For the rest, put each walked project that is not in the set on the
  result. Do not skip it silently: under the default filter, that would also drop every edge into its namespaces.

### RR-core-10

- **Where:** `readme.md:29`, `readme.md:40`, `glossary.md:12`
- **Fix:** edit the documents. Reword `readme.md:29` after RR-core-01 is settled.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T5 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
