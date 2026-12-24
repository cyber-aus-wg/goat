# 103-typescript · Review checklist

[Specification](spec.md) · [Implementation plan](plan.md) · [Task list](tasks.md) · [Acceptance](../acceptance.md)

Record the evidence or outstanding issue beside each check.

## Scope and planning

- [ ] CHK001 The design, specification, plan and tasks all identify 103-typescript and preserve the eight workflows. There is no extra contract feature, portal, service or runtime dependency on another implementation.
- [ ] CHK002 The selected project under `implementations/typescript/` builds independently. Public types use nouns, methods use verb phrases and dependencies point from the web interfaces to the shared local operations.
- [ ] CHK003 Test-first evidence exists for each behaviour. The feature uses the six-field Goat record, one SQLite table and one predefined identity. Acceptance rests on observed results from the deployed fixture.
- [ ] CHK004 Known decisions, unresolved shared cases and effective test settings are recorded. No unconfirmed binding, search behaviour or limit is presented as an agreed default.

## Story verification

- [ ] CHK005 US1 · T012–T016 · FR-01, FR-02, FR-03, FR-07 · SC-01. Valid login and read succeed. Invalid credentials, expiry and replay fail. A search miss does not change the revision.
- [ ] CHK006 Check Express session authorisation before protected handlers. Verify logout invalidates the saved session at the server and clears the cookie. Exercise expiry and restart with the selected session mechanism.
- [ ] CHK007 US2 · T017–T020 · FR-06, FR-08 · SC-02. Verify a single state change, repeat conflict, reset in both states, positive private control and blocked ordinary and public reset attempts.
- [ ] CHK008 T004–T011 and T030–T031. Persist changes and revision together. Prove interrupted-write integrity, restart preservation and a different instance ID.
- [ ] CHK009 US3 · T021–T027 · FR-04, FR-05 · SC-03. Cross-check native forms and JSON. Compare both accepted image formats byte for byte. Invalid changes leave all six fields intact.
- [ ] CHK010 Exercise the actual middleware order. Keep JSON, URL-encoded and multipart parsing scoped to the relevant routes. Check repeated keys before conversion loses them, distinguish byte counts from JavaScript string length and test malformed bodies without changing the row.
- [ ] CHK011 T-07 · SC-04. Verify the entire Chromium journey, assets, logout isolation and API agreement. Serve a single HTML form page from Express. Exercise the running compiled application with native URL-encoded form, JSON and multipart processing.
- [ ] CHK012 US4 · T028–T033 · SC-04 and SC-05. Run the compiled output under Node.js. Compare form, JSON and multipart middleware behaviour, including repeated values. Distinguish a server-level request rejection from an Express parser error and a handler rejection.
- [ ] CHK013 T-09 and T-10. Check the same release and database, independent receipts, all eight steps, the separate detection-only run and restored enforcement. Verify each negative control produces the correct failure, error or inconclusive result.
- [ ] CHK014 No automatic Eat retry or cached read masked an outcome. Earlier observations remain intact. Step 5 captures Alive before the successful step 6. No direct comparison exception remains.

## Release and continuity

- [ ] CHK015 T034–T035 · SC-06. Published deployment and rollback procedures have been exercised. Review all scoped control references and record outstanding site evidence separately.
- [ ] CHK016 T036–T038 · SEC-01 to SEC-03. Clean release identity, notices, dependency audit, source, package and effective deployment checks cover the actual candidate.
- [ ] CHK017 T039–T041 · SEC-04 to SEC-06. Document fixes, regression evidence and rescans. Local and CI decisions match, missing coverage blocks promotion and the installed artefact matches the approved one.
- [ ] CHK018 T042. Confirm no private guidance, prompts, credentials, live data or raw evidence is tracked. Reconcile `handoff-103.md`, status and pending work. Never sign off unexecuted checks.
