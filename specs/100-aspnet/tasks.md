# 100-aspnet · Implementation tasks

[Specification](spec.md) · [Plan](plan.md) · [Review](checklist.md)

Work in order within this feature except for the two independent red test tasks marked [P]. Each language owns a separate tree. Run isolated tests first, then verify the actual deployed build. Update the handoff at checkpoints and before interruption. An unrun test remains unchecked.

## 1. Prepare the feature

Start here. Test IDs with hyphens refer to the shared acceptance cases. The T001-style IDs are local tasks.

- [X] T001 Read [status](../../status.md), the local principles, specification and plan. Claim only 100-aspnet. Create or resume `specs/100-aspnet/handoff-100.md` with evidence, decisions and first unchecked task.
- [X] T002 Inspect `implementations/aspnet/CyberAus.Goat.csproj` and the available build and deployment environment. Record versions, native prerequisites and missing integration inputs in `specs/100-aspnet/handoff-100.md`. Continue independent work.
- [X] T003 Prepare `implementations/aspnet/CyberAus.Goat.csproj`, `implementations/aspnet/CyberAus.Goat.Tests/` and an isolated test fixture with known text and original photo bytes. Configure xUnit, dependency locking and test discovery. Verify a deliberate failed assertion is reported and remove that probe.

## 2. Data, validation and storage

Complete T003 before this phase. Work in small red, green and refactor cycles. Retain the red result for each new behaviour.

- [X] T004 Write failing T-01 tests in `implementations/aspnet/CyberAus.Goat.Tests/GoatTests.cs` for six-field round trips, Alive, Eat, repeat conflict, reset from both states and relative revisions. Verify a changed field or incorrect delta is detected.
- [X] T005 Implement the six properties and Eat and reset transitions in `implementations/aspnet/Goat.cs`. Pass T-01 model cases and document the invariants.
- [X] T006 Write failing T-06 tests in `implementations/aspnet/CyberAus.Goat.Tests/ValidationTests.cs` using the design field table. Include Unicode scalar counts, image size versus valid content, filename, empty description and missing name. Test the specified type and range restrictions.
- [X] T007 Implement server-side model validation in `implementations/aspnet/Goat.cs`. Confirm malformed or prohibited changes leave the original object intact. Keep transport-specific checks at the boundary.
- [X] T008 Write T-01 real SQLite tests in `implementations/aspnet/CyberAus.Goat.Tests/StoreTests.cs` for initial seed, one row, bound name search, binary round-trip, interrupted update, fresh open and reset at a nonzero revision.
- [X] T009 Implement `implementations/aspnet/GoatStore.cs`. Bind values and commit the record plus revision atomically. Preserve previously stored data on restart. Rerun the real store tests, including rollback and old-photo retention.
- [ ] T010 Write failing T-04 and T-05 operation tests in `implementations/aspnet/CyberAus.Goat.Tests/OperationsTests.cs`. Apply edits and valid and rejected photograph replacements while Alive and Eaten. Assert full before and after records.
- [ ] T011 Complete edit and upload operations in `implementations/aspnet/Goat.cs` and `implementations/aspnet/GoatStore.cs`. Make both transports use the same validation and write behaviour. Pass operation tests before wiring handlers.

## 3. US1 · Authentication, search and view · P1

Requires T011. First usable slice is an authenticated read and logout on the native host.

- [ ] T012 [US1] Write failing T-02 and T-03 tests in `implementations/aspnet/CyberAus.Goat.Tests/SessionTests.cs` for anonymous denial, invalid credentials, login, exact search, absent result, photo read, logout, replay and expiry.
- [ ] T013 [US1] Configure `implementations/aspnet/Global.asax.cs` and `implementations/aspnet/GoatController.cs` for session checks, login and logout. Exercise Forms Authentication and ASP.NET session state. Check that an unauthorised API request returns 401 without an HTML sign-in redirect. Reject a previously captured ticket after logout, including after a pool recycle.
- [ ] T014 [US1] Implement GET /api/goat, name search and GET /api/goat/photo in `implementations/aspnet/GoatController.cs`. Verify image bytes and unchanged revisions with an actual HTTP client.
- [ ] T015 [US1] Write failing Playwright tests in `implementations/aspnet/CyberAus.Goat.Tests/BrowserReadTests.cs` for the two page states, login errors, matching and absent search results, photograph, session isolation and logout.
- [ ] T016 [US1] Implement the corresponding controls and rendering in `implementations/aspnet/Default.aspx` and `implementations/aspnet/Default.aspx.cs`. Check signed-out content, escaped text and after-logout access. Run T-02 and T-03 on IIS on Windows Server 2025.

## 4. US2 · Eat and private reset · P1

Requires the authenticated slice. No test fixture marker handling belongs in this code.

- [ ] T017 [US2] Write HTTP and persistence cases in `implementations/aspnet/CyberAus.Goat.Tests/TransitionsTests.cs` for Eat, 409 repeat, denied reset and successful private reset from each state. Check T-01 and T-08 using a fresh read.
- [ ] T018 [US2] Wire POST /api/goat/eat and POST /control/reset in `implementations/aspnet/GoatController.cs` with route separation in `implementations/aspnet/Web.config`. Reject ordinary authority even on the private path. Preserve the photograph and evidence history.
- [ ] T019 [US2] Write failing T-07 tests in `implementations/aspnet/CyberAus.Goat.Tests/BrowserEatTests.cs` for Alive, Eat, refresh, repeat conflict, private reset from the harness and no public reset control.
- [ ] T020 [US2] Wire Eat and the alternate illustration in `implementations/aspnet/Default.aspx` and `implementations/aspnet/Default.aspx.cs`. Recheck the entire object across refresh, repeat and reset. Prove one increment per successful operation.

## 5. US3 · Edit and photographs · P2

Shares the page and API with US2. Finish those edits first. Use the two independent test files below in parallel if useful.

- [ ] T021 [P] [US3] Write red T-04 HTTP tests in `implementations/aspnet/CyberAus.Goat.Tests/EditTests.cs` for PUT /api/goat, exact Unicode round-trip, empty description, invalid types, incomplete updates and attempts to edit read-only fields.
- [ ] T022 [P] [US3] Write red T-05 HTTP tests in `implementations/aspnet/CyberAus.Goat.Tests/PhotoTests.cs` for multipart POST /api/goat/photo, both image formats, independent file and body limits, count, filename, invalid content and retained bytes. Use a distinct database.
- [ ] T023 [US3] After T021 and T022 implement both write handlers in `implementations/aspnet/GoatController.cs`. Persist only validated fields. Verify both suites and the earlier read tests against the running application.
- [ ] T024 [US3] Write failing browser cases in `implementations/aspnet/CyberAus.Goat.Tests/BrowserEditTests.cs` covering save, upload, validation feedback, read-back through the API and the reverse direction.
- [ ] T025 [US3] Finish the page in `implementations/aspnet/Default.aspx` and `implementations/aspnet/Default.aspx.cs`. Use Page_Load for the initial read. Do not overwrite posted values before control events run. Use DisplayGoat after each operation and EatGoat_Click for the native button. Keep the page and GoatController on the same GoatStore. Protect App_Data and deploy without replacing the live database. Run T-04 and T-05 and the complete T-07 Chromium journey.
- [ ] T026 [US3] Add failing T-06 transport cases in `implementations/aspnet/CyberAus.Goat.Tests/LimitsTests.cs`. Vary one HTTP limit at a time. Compare the field validator, native parser and host with an ordinary successful control. Include unsupported methods and content types.
- [ ] T027 [US3] Complete `implementations/aspnet/Web.config` and `implementations/aspnet/GoatController.cs` validation. Measure complete Web Forms posts including generated hidden fields. Compare effective IIS request filtering, System.Web body limits and application limits using the correct units. Keep framework fields separate from editable business fields. Preserve validation and ViewState protections. Record the actual rejecting layer and preserve the entire record after any denial.

## 6. US4 · Deployed evidence and comparison · P1

Requires the local workflows. Run comparison only on the isolated fixture. Use the independent origin log and distinguish incomplete evidence from failure.

- [ ] T028 [US4] Write failing observation tests in `implementations/aspnet/CyberAus.Goat.Tests/EvidenceTests.cs` for input rejection, authorisation denial, successful mutation, application error, redaction, reset continuity and restart. Include a missing-record fixture.
- [ ] T029 [US4] Implement lifecycle logging in `implementations/aspnet/Global.asax.cs` and operation observations in `implementations/aspnet/GoatController.cs` and `implementations/aspnet/GoatStore.cs`. Use Global.asax with Global.asax.cs. Register Web API 2 routes and allocate the instance ID on Application_Start. Establish correlation on Application_BeginRequest, record duration and status on Application_EndRequest and sanitise Application_Error. Obtain separate IIS receipts even for requests that never enter System.Web. Correlate browser writes from `implementations/aspnet/Default.aspx.cs` as well.
- [ ] T030 [US4] Add deployed checks to `implementations/aspnet/CyberAus.Goat.Tests/DeploymentTests.cs` for host identity, restart, fixture preservation, restricted data paths and reset access. Check the successful control before testing denial.
- [ ] T031 [US4] Publish to a disposable target. Publish externally with a .NET Framework 4.8.1 targeting pack and the Web Application build targets. Deploy only published files to an IIS application in an Integrated CLR v4.0 pool. Confirm ASP.NET role services, native SQLite compatibility and write access limited to the data location. Test a pool recycle and a fresh authenticated read. Record verified commands in `implementations/aspnet/README.md`. Perform the T-01 restart, T-02 replay and T-08 private access tests on the installed build.
- [ ] T032 [US4] Implement and run T-09 comparison tests in `implementations/aspnet/CyberAus.Goat.Tests/ComparisonTests.cs`. Compare curl and Chromium observations with equivalent starting state and a new ID per operation. Capture a real postback, verify framework state fields were present without storing their contents, and match it to one handler call. Compare with an equivalent Web API 2 transaction. Check an early IIS denial separately.
- [ ] T033 [US4] Follow [T-10](../acceptance.md#does-the-goat-survive) with Trex. Retain step 5 and step 6 separately. Check negative controls and detection-only delivery. Restore enforcement, remove direct access and retest. Record result references in `specs/100-aspnet/handoff-100.md`.

## 7. Verification, release and handoff

Local release work can proceed while an external lab check is pending. Keep deployment acceptance open until its own evidence exists.

- [ ] T034 Check `implementations/aspnet/README.md` for clean build, configuration, credentials supplied out of band, restart, deployment, control-path policy, evidence collection, backup, restore and rollback. Document the actual MSBuild restore, build and publish commands, xUnit runner and IIS deployment checks. Verify the assembly and root namespace CyberAus.Goat and test assembly CyberAus.Goat.Tests. Exercise the instructions on an isolated clean target.
- [ ] T035 Implement the [matrix](../control-matrix.json) checks in `implementations/aspnet/CyberAus.Goat.Tests/AssuranceTests.cs` for 100-aspnet. Resolve 107 IDs and 30 work orders. Produce the scoped evidence checklist and reader with passing and failing fixtures. Test missing, duplicate, stale, wrong-build and newly applicable cases. Keep host responsibilities separate from application tests.
- [ ] T036 SEC-01 · Create the clean package from `implementations/aspnet/CyberAus.Goat.csproj`. Freeze dependency inputs, runtime and release digest, generate the SBOM and verify MIT metadata, dependency notices and root LICENSE. Record any site-owned runtime separately.
- [ ] T037 SEC-02 · Review `implementations/aspnet/` and run redacted secret, source and dependency checks. Run .NET security analysers and full NuGet audit (NuGetAuditMode=all where supported). Include native SQLite binaries, Web.config transforms and the separately managed Windows and IIS prerequisites. Inspect validation, logging, database binding and control authorisation.
- [ ] T038 SEC-03 · Scan the complete staged distribution and rendered settings for IIS on Windows Server 2025. Reconcile scanner coverage and advisory freshness against the inventory. Verify listeners, private files and privileges on the candidate.
- [ ] T039 SEC-04 · Record and fix every confirmed finding in its originating file under `implementations/aspnet/`. Remove unused affected dependencies. Keep unresolved findings visible with owners and original evidence.
- [ ] T040 SEC-05 · For each verified defect add a regression under `implementations/aspnet/CyberAus.Goat.Tests/`. Demonstrate red then green. Rebuild, repeat SEC-01 through SEC-04 and rerun T-01 through T-10 and recovery checks for changed candidates.
- [ ] T041 SEC-06 · Implement the same verification command locally and in `.github/workflows/goat-aspnet.yml`. Test the negative release fixtures in [release checks](../acceptance.md#release-checks). Bind the decision to the exact tested artefact and confirm deployed identity.
- [ ] T042 Review [checklist](checklist.md). Reconcile unchecked or failed work and update `specs/100-aspnet/handoff-100.md` and the 100-aspnet row in `status.md`. Report build readiness, integration and site evidence separately.
