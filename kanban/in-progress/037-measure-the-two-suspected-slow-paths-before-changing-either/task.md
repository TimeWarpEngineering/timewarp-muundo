# Measure the two suspected slow paths before changing either

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 031
- 034

## Checklist

- [ ] **RR-core-09:** `.gitignore` check repeats work per rule on every solution read.
- [ ] **RR-roslyn-08:** Loading starts a new build host process for each project it opens.

## What to do

This task only measures. Time `ListProjects` against `Read` on the `timewarp-ganda` solution. On
`timewarp-architecture.slnx`, time the open loop, the diagnostics, and the walk separately. Propose a change only if the
numbers support one.

## Findings

### RR-core-09

- **Where:** `source/timewarp-muundo/git-ignore-rules.cs:75-87`; called for every solution at
  `source/timewarp-muundo/project-set-reader.cs:101`
- **Fix:** group rules by base directory, compute the relative path once per group, and walk the rules from last to
  first, stopping at the first match. Do this only if the measurement supports it.

### RR-roslyn-08

- **Where:** `source/timewarp-muundo-roslyn/namespace-reader.cs:64-83`, `:88-92`, and `:116-141`
- **Fix:** open a solution input with `OpenSolutionAsync`, which uses one build host for all
  projects and also turns a load failure into a diagnostic. Then compile and walk independent projects in parallel, with
  one builder for each project.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T17 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
