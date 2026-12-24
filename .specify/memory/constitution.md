# Goat Constitution

The project constitution for Goat, CyberAus's single-record canary web application. It derives from [design/Goat-design.md](../../design/Goat-design.md), which is the authority for shared behaviour; this file records the non-negotiable principles that govern how features are specified, implemented and verified.

## Core Principles

### I. One Page, One Identity, One Record (NON-NEGOTIABLE)

Goat stays a small, independently reviewable canary. Every implementation keeps one page with signed-out and signed-in views, one predefined test identity, one goat record and one SQLite table holding the photograph with the other properties. The same business operations are shared between native browser controls and the REST API; handlers stay thin so the two interfaces cannot apply different state-transition rules. Multiple goats, comments, a general file manager, administration pages, separate diagnostics endpoints, registration and user management are out of scope. If removing a feature leaves meaningful protection coverage unchanged, remove it.

### II. Evidence Over Status Codes (NON-NEGOTIABLE)

An HTTP response alone cannot establish what happened. A gateway, IIS or the application can deny a request, and a goat that still appears alive could mean an OpenWAF block, an expired session, an offline origin or a stale page. Every implementation must make an accepted write, a rejected write and a request that never arrived distinguishable:

- The revision increments exactly once per successful edit, upload, Eat and reset, is persisted together with the change, and is never rewound by a reset. A repeat Eat returns a state conflict and leaves the revision unchanged.
- Observations (run ID, per-request correlation ID, UTC timestamp, duration, application instance ID and build, handler invocation counts, state and revision before and after a write) stay available to Trex and the verifier without adding another persistent business entity.
- Never infer a gateway block from HTTP status alone; a 403 may come from the application or the gateway. Attribute decisions only from evidence: expected decision, no upstream dispatch, complete origin observations, unchanged revision at the denial step, and successful operations on either side of it.

### III. Test-First (NON-NEGOTIABLE)

Write the failing test first, implement the smallest change that passes it, then refactor with the tests running. Work in order: data object, serialisation and validation; persistence and business operations; HTTP interface; native page controls; complete browser sequence. Use xUnit for .NET and the corresponding language's tooling elsewhere; use Playwright with Chromium for browser workflows and HTTP command-line checks for direct and protected paths. Cover every applicable boundary below the minimum, at the minimum, just above it, nominal, just below the maximum, at the maximum and just above it, repeating text cases across ASCII, accented characters, Asian characters, emoji, whitespace and punctuation. Vary one limit at a time so results attribute to the intended check. Mark a task complete only after verification; keep tests reproducible from a clean checkout.

### IV. Real Hosts and Real Storage (NON-NEGOTIABLE)

Acceptance runs against real SQLite databases and real hosts, never mocks in place of the framework's native behaviour. ASP.NET Framework exercises real Web Forms server controls, postbacks, ViewState and event validation; each implementation uses its native request processing, including query strings, forms, JSON, session cookies and multipart uploads. The protected and direct comparison paths must reach the same running build and backing record. Serialise state-changing test runs against a given database; different language implementations run independently with separate fixtures. Starting or recycling the application must preserve the stored record and expose the instance change in the logs.

### V. Validation Before Commit, Encoding on Render

Validate on the server before committing any change: required values, nulls, empty and whitespace-only values, types, unexpected and duplicate parameters, malformed encoding, JSON syntax and media types, against the field rules and HTTP limits in the design. Measure text lengths in Unicode scalar values and transport sizes in bytes; a zero-length description is valid; only name and description are editable through the JSON update. Encode user-supplied text when rendering it. A rejected operation leaves the entire record unchanged, including preserving the previous photograph on a failed upload.

## Scope, Stack and Security Constraints

- **Stack.** One independently deployable application per language with its native framework and local SQLite: ASP.NET Framework 4.8.1 on IIS/Windows Server 2025 (feature 100), Flask/Gunicorn (101), ASP.NET Core/Kestrel (102), TypeScript/Express/Node.js (103). No external database service, no shared runtime library or contract feature across languages, and no dependency on OpenWAF internals.
- **Configuration.** `Web.config` for the ASP.NET implementation; each language keeps its own native equivalents. The SQLite database lives in application data (`App_Data/goat.db` for feature 100).
- **Private control path.** Fixture reset runs only over `/control/reset` on the private test management path, never through the public listener. An ordinary application session alone does not grant access to reset. Deployment verification removes the direct comparison exception and confirms ordinary clients cannot reach the origin directly.
- **Secrets and data hygiene.** Keep passwords, session secrets, raw logs, live data and private generation inputs out of logs and out of Git. Before staging, merge ignore entries for `.private/`, local guidance and prompts, secret settings, generated databases, build outputs and raw evidence into the existing `.gitignore`; verify exclusions and check already-tracked paths.
- **Licensing.** MIT for CyberAus work; preserve third-party notices.

## Development Workflow and Quality Gates

1. **Follow the Spec Kit process per feature.** Read `status.md` first; a named feature takes precedence. Work from the feature folder's `spec.md`, `plan.md`, `tasks.md` and `checklist.md`; use `/speckit-implement` when available, otherwise follow the task list directly. Create the handoff on starting implementation and update it at each verified checkpoint and before pausing: decisions, changed paths, completed task IDs, commands and results, evidence references, blockers and the next exact task.
2. **Keep ownership clean.** Update only your status row and feature files; preserve other agents' updates. An active assignment belongs to its existing worker. Features may run concurrently in separate trees and databases; serialise writes to a single fixture.
3. **Use the design as authority.** The shared design carries workflows, object model, validation boundaries and acceptance expectations; keep language-specific choices in the relevant feature folder. There is no separate contract feature or prerequisite shared code project. Reconcile any mismatch between handoff and actual files before resuming.
4. **Complete the six release checks** (SEC-01 through SEC-06) on the final candidate: build inventory, source/secrets/dependency review, package and running-configuration inspection, confirmed-finding fixes, regression tests with rebuild and rescan, and identical local and CI decisions for the verified candidate. Record build, lab acceptance and site evidence separately; an incomplete mandatory check stays open.
5. **Acceptance verdicts.** A successful enforcement result requires all required observations to agree. Pass when they do; Fail when a prohibited request reaches the origin, a forbidden change occurs or an attributable result differs; Inconclusive when records are incomplete or attribution fails (preserve affirmative evidence of failure); Test error when fixture, credentials, reset or runner prevents a valid comparison. A missing, inconclusive or erroneous mandatory test prevents acceptance; preserve each attempt before retrying.

## Governance

This constitution supersedes all other practices for Goat feature work. The design document remains the authority for shared behaviour; where this file and the design disagree, the design wins and this file must be amended to match. Amendments require a documented change with its rationale, an updated version and date below, and reconciliation of any affected feature specifications. All reviews and PRs must verify compliance; added complexity must be justified against meaningful protection coverage. Use [AGENTS.md](../../AGENTS.md) for contributor workflow guidance and the design document for runtime behaviour.

**Version**: 1.0.0 | **Ratified**: 2026-12-24 | **Last Amended**: 2026-12-24
