# Goat contributor instructions

Goat is CyberAus’s single-record canary web application. Trex runs the cases. OpenWAF makes policy decisions. Goat records what actually reached the application. Use the [design](design/Goat-design.md) as the authority for shared behaviour.

## Start or resume

1. Read [status.md](status.md). A named feature takes precedence. For `implement`, resume unfinished work you own, otherwise take the first available feature in numeric order. Start with 100. An active assignment belongs to its existing worker.
2. Read only the selected folder’s `handoff-NNN.md` if present, `constitution-part.md`, `spec.md`, `plan.md`, `tasks.md` and `checklist.md`. Substitute the feature number for NNN. Consult the relevant design and [acceptance](specs/acceptance.md) sections. Load [control records](specs/control-matrix.json) by feature and task when needed.
3. Use the listed `/speckit-implement` command when available. Otherwise follow the same task list directly. Inspect actual files and test results before resuming. Reconcile any mismatch in the handoff. Start at the first unmet prerequisite.
4. Update only your status row and feature files. Create the handoff on starting implementation. At each verified checkpoint and before pausing, record decisions, changed paths, completed task IDs, commands and results, evidence references, blockers and the next exact task. Mark tasks complete only after verification. Preserve other agents’ updates.
5. On `implement`, continue through available features until complete or genuinely blocked. If a lab dependency is unavailable, retain the pending tests and proceed with independent work. Features may run concurrently in separate trees and databases. Serialise writes to a single fixture.

## Engineering rules

- Keep one page, one predefined test identity and one SQLite row per implementation. Share operations within the application. Keep web and API handlers thin. No cross-language library, contract feature or marker handling in Goat.
- Write the failing test first. Implement, rerun and refactor. Start with the object, serialisation and validation, then storage, operations, HTTP, page controls and the Chromium sequence. Fix causes of failure. Use real SQLite and real hosts for acceptance.
- Use noun class names, verb-phrase methods, idiomatic language casing and small public interfaces. Explain intent in public API documentation. Validate on the server. Keep secrets, raw logs, live data and private generation inputs outside Git. Before staging, merge ignore entries for `.private/`, local guidance and prompts, secret settings, generated databases, build outputs and raw evidence into the existing `.gitignore`. Verify exclusions and check already tracked paths.
- Use MIT for CyberAus work. Preserve third-party notices. Keep tests reproducible from a clean checkout.

## Completion

The implementing agent owns these six checks on the final candidate. See [release checks](specs/acceptance.md#release-checks).

| ID | Required work |
|---|---|
| SEC-01 | Identify the build, locked inputs and inventory. |
| SEC-02 | Review source, secrets and dependencies. |
| SEC-03 | Inspect the final package and running configuration. |
| SEC-04 | Track and fix confirmed findings. |
| SEC-05 | Add regression tests, rebuild and rescan. |
| SEC-06 | Require identical local and CI decisions for the verified candidate. |

Record build, lab acceptance and site evidence separately. An incomplete mandatory check stays open. Finish only with verified tasks, checklist, deployment instructions and current handoff. Never infer a gateway block from HTTP status alone.
