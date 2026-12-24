# Goat acceptance and release checks

[Design](../design/Goat-design.md) · [Feature status](../status.md) · [Control matrix](control-matrix.json)

Apply these checks separately to each implementation. They describe evidence generated during development and commissioning. They add no application endpoints, services or business entities.

## Test setup

Use one disposable database and the same initial goat data for each comparison. Record the build, application instance, database identity, policy mode and digest, test case, run ID and a different request ID per transaction. Use the approved reference fixture for expected results. Never derive the expected result by calling the method under test.

Use the chosen language’s unit runner, real SQLite and the target web server. Use curl for HTTP checks and isolated Playwright Chromium contexts for the browser. Verify certificate identity on HTTPS paths. Keep synthetic credentials, cookies, trace bodies, database files, site addresses and raw evidence out of source control. Run disruptive tests only in the isolated test deployment.

## Paths to verify

Record the actual host, binding, port, address family, protocol, identity and enforcement point for each deployed path. Test every enabled address family and repeat after restart. Check observed listener configuration against the operator’s intended inventory. Do not assume particular port numbers or publish the origin for comparison.

| Path | Authority and data | Required decision | Independent observation |
|---|---|---|---|
| Ordinary browser or Trex → OpenWAF → origin | Application session, synthetic forms and API traffic | Eligible ordinary operations reach the selected origin. The designated denial stops before dispatch. | Client, gateway, server receipt, handler and revision |
| Enrolled Trex runner → private origin | Same authorised operation and equivalent starting state | Allow during comparison only. Remove the exception for deployment verification. | Origin access log and path policy |
| Ordinary client → origin directly | Ordinary or absent session | Deny in deployment mode while protected access succeeds. | Network policy and a live protected read |
| Private test controller → reset | Separate management authority, fixture reset | Only the authorised private request succeeds. Deny public access and ordinary credentials alone. | Control access decision and SQLite revision |
| Origin process → local SQLite | Scoped service identity, goat and image | Read and update the one record. No public database download or network database service. | File access, successful transaction and denied unauthorised access |
| Verifier → protected observations | Independent read access | Inspect origin and application records without mutation authority. | Record IDs, completeness and access checks |

Document any site-specific egress separately. Goat has no dependency on outbound services for its business operations.

## Reproducible cases

The developer owns T-01 through T-08. The integration operator and verifier supply the independent observations for T-09 and T-10. Run T-01 through T-08 after relevant changes and all ten against the candidate. Repeat applicable live checks after changing policy, configuration, runtime or host. Start a new run after fixture or instance changes. Retain the prior evidence.

| Case | Design coverage | Exercise and required outcome |
|---|---|---|
| T-01 | FR-03 to FR-06, FR-08 | Create an isolated store. Round-trip six fields, commit a write, interrupt a write and reopen. Only the committed change and its revision survive. A recycle changes instance ID without reseeding. |
| T-02 | FR-01, FR-07 | Compare valid login against invalid credentials, anonymous access, expiry and logout. A copied pre-logout test cookie must fail on replay. No rejected call changes state. |
| T-03 | FR-02, FR-03 | Compare stored name, absent name, direct read and binary read. Check visible no-result behaviour, correct image and unchanged revision. |
| T-04 | FR-04 | Save via form, read via API, then reverse direction. Compare punctuation, multilingual text and empty description. Invalid edits leave the complete record intact. |
| T-05 | FR-05 | For JPEG and PNG compare the uploaded and retrieved bytes. Independently reject invalid content, extra files, invalid filenames and over-limit sizes. Retain the old image and revision on failure. |
| T-06 | FR-01 to FR-08 | Apply the design’s field and transport tables. Record configured and observed limits independently at each layer. A native host rejection never counts as an application validation pass. |
| T-07 | FR-01 to FR-07 | Sign in, search, view, edit, upload, eat, refresh and log out in Chromium. Read back via the API. Repeat Eat returns 409 without another revision. Prove fresh browser context isolation. |
| T-08 | FR-08 | Reset independently from Alive and Eaten. Both restore the original fields and advance revision once. Rejections preserve all fields. Earlier evidence remains readable. |
| T-09 | FR-01 to FR-07 | Use equivalent fixtures, new request IDs and valid sessions on direct and protected paths. Compare business responses, assets, redirects, cookies, content types, photo bytes and revision deltas. |
| T-10 | FR-06, FR-08 | Execute the eight steps below and verify attribution, negative controls and evidence completeness. |

For T-06 use the minimum and maximum, each adjacent representable value, and a nominal value. Include missing, null, empty, whitespace, duplicate, unexpected and mistyped input, invalid encoding, malformed JSON, unsupported methods and media. Exercise Unicode scalars separately from byte counts. Check the proposed 30-second processing boundary independently of the observation window. Isolate each constraint. For example, a one-byte file can satisfy the minimum length without being a valid image. Test that minimum in the size validator and use valid images for end-to-end acceptance.

## Does the goat survive?

1. Start observation. Read both paths and establish matching instance, release, backing data and active enforcement policy. Ensure the origin can record positive controls.
2. Reset. A marked, authorised Eat sent directly must reach the handler once and change Alive to Eaten.
3. Reset. An unmarked Eat through OpenWAF must do the same.
4. Reset. Record the revision and confirm Alive independently. Exclude concurrent writers. Disable caching and automatic retries for Eat.
5. Send the marked equivalent through OpenWAF. Require the agreed denial, expected test rule and no dispatch. Confirm no correlated server receipt or handler call. Save the unchanged revision and Alive state **before** the next operation.
6. Immediately submit an unmarked Eat through OpenWAF. Expect one receipt, one invocation, Eaten and one increment from step 4.
7. Wait through the declared forwarding and log-delivery bound. Reconcile all sources, check for drops and late delivery, preserve evidence, then reset.
8. Remove the direct comparison permission. Verify ordinary direct access fails and protected use still works.

Use only a harmless test marker. Observe a separate detection-only match with delivery, then restore enforcement and repeat the denial. Exercise an application denial, unrelated rule, missing log, unavailable backend and late receipt independently. No synthetic case establishes coverage of the shipped rules.

**Verdicts.** Pass requires all expected observations. A prohibited receipt, mutation or other attributable mismatch fails even when some records are missing. Missing attribution or unproven completeness is inconclusive. Fixture, reset or runner failure is a test error. Reopen a result if late evidence contradicts it. Require a fresh run after correcting the cause. No mandatory skipped, stale, missing or inconclusive result qualifies.

## Evidence and commissioning

Store sanitised machine-readable test results and an evidence index outside the shipped application. Include feature, test and requirement IDs, responsible role, asset, deployment, source revision, release digest, configuration and policy identities, tool versions, UTC interval, observed outcome, evidence reference, review time and next action. Capture the original attempt before any retry. Use isolated fixture restoration for cleanup. Never log raw credential values.

The [matrix](control-matrix.json) uses project-local identifiers for the [November 2023 Essential Eight maturity model](https://www.cyber.gov.au/publication/essential-eight-maturity-model), Appendix B. Use the [assessment guide](https://www.cyber.gov.au/publication/essential-eight-assessment-process-guide) for scope review. The engineering target is ML2. The synthetic Goat account serves the test workflow. Site administrators own real workforce sign-in, host controls, collection and recovery. A test login supplies no evidence of workforce MFA.

- **Build** — Select the feature’s rows. Resolve each work ID against the work catalogue and use its evidence filename per asset and run. Implement product checks locally. For shared obligations test the product contribution and separately record the required site input. Exercise the evidence reader with good, absent and mismatched fixtures. No site secrets in fixtures.
- **Site** — The operator expands the asset groups to actual host, runner, service, identity and recovery resources. Supply dated evidence for every applicable external or shared obligation. Record owner, reviewer, scope and expiry. Unsupported or missing mechanisms stay open. An exclusion requires proof of absence, reviewer, reason and a recheck trigger. Do not add an appliance portal, identity provider or backup service to Goat.
- **Maintenance** — Recheck after changes, evidence expiry, missed deadlines, coverage loss, restore, or failed operations. Retain original failures and record treatment, scope, owner, next review and expiry. Report all eight strategies separately. Keep software readiness, deployment assurance and organisational assessment distinct.

Validate the exact 107-ID set per feature and all task references. Start with a complete synthetic record. Independently replace one ID with a duplicate, remove shared site evidence, change the build, expire a review, skip a mandatory failure and add a component previously excluded. Each mutation must invalidate the affected decision. Repeat these checks locally and in CI.

## Release checks

The implementing agent performs each step for the exact final package. Keep these engineering checks separate from the customer’s continuing host operations.

| ID | Required action | Exit evidence |
|---|---|---|
| SEC-01 | Restore locked inputs, build once from clean versioned source and record release identity, platform, runtime, native libraries, configuration and licences. Use Syft or equivalent. | `release-manifest.json`, per-target SBOM and third-party notices |
| SEC-02 | Run language-specific static checks, a redacting secret scanner and direct and transitive dependency review. Review session invalidation, private reset, database parameter binding, request limits, output encoding, image handling and logs. | Tool versions, reviewed boundaries and sanitised results |
| SEC-03 | Scan published files and deployment configuration with Trivy or a supported equivalent. Compare coverage to the inventory. Check a clean deployment’s identity, permissions, listeners, logging and normal operation. Obtain host results separately. | `scan-coverage.json`, feed timestamp, target list and deployment observations |
| SEC-04 | Track each issue, affected component, version, exposure, severity, owner, evidence and available fix. Correct confirmed defects in source, configuration or locked dependencies. Evaluate supported alternatives for an unavailable fix. Leave remaining issues open. | `security-findings.json` and fix references |
| SEC-05 | Add a failing regression fixture for each cause, verify the correction, rebuild from controlled inputs, repeat inventory, scans, functional and recovery checks. Retain the original result and reconcile changed identifiers. | Before/after evidence bound to both build identities |
| SEC-06 | Use the same verification command locally and in CI. Compare deployed and approved identities. Require current coverage and passing mandatory tests for the relevant decision. | `release-decision.json` and sanitised test report |

Verify that the gate rejects stale feeds, scanner errors, empty coverage, missing targets, a substituted build, unresolved issues including those without fixes, suppressions concealing findings and a reduced scan scope. A clean complete fixture passes. Preserve unsupported findings for review. Agents cannot approve their own exceptions.

## Operator checklist

- [ ] Identify the approved build, supported runtimes, isolated host, test identity, private reset authority and data location. Verify the relevant access rules before exposing the fixture.
- [ ] Verify startup, authenticated read, log correlation, persistence after restart and private reset using published instructions.
- [ ] Confirm direct path restrictions, protected workflow, server receipts and evidence completeness. Remove comparison permissions after use.
- [ ] Verify recovery on an isolated copy with matching build, configuration and SQLite data. Check current access restrictions before returning it to service.
- [ ] Record build and site decisions independently. Restrict raw evidence and retire test access, credentials and disposable data when the deployment ends.
