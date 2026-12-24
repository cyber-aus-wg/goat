# 101-python · Implementation tasks

[Specification](spec.md) · [Plan](plan.md) · [Review](checklist.md)

Work in order within this feature except for the two independent red test tasks marked [P]. Each language owns a separate tree. Run isolated tests first, then verify the actual deployed build. Update the handoff at checkpoints and before interruption. An unrun test remains unchecked.

## 1. Prepare the feature

Start here. Test IDs with hyphens refer to the shared acceptance cases. The T001-style IDs are local tasks.

- [ ] T001 Read [status](../../status.md), the local principles, specification and plan. Claim only 101-python. Create or resume `specs/101-python/handoff-101.md` with evidence, decisions and first unchecked task.
- [ ] T002 Inspect `implementations/python/pyproject.toml` and the available build and deployment environment. Record versions, native prerequisites and missing integration inputs in `specs/101-python/handoff-101.md`. Continue independent work.
- [ ] T003 Prepare `implementations/python/pyproject.toml`, `implementations/python/tests/` and an isolated test fixture with known text and original photo bytes. Configure pytest, dependency locking and test discovery. Verify a deliberate failed assertion is reported and remove that probe.

## 2. Data, validation and storage

Complete T003 before this phase. Work in small red, green and refactor cycles. Retain the red result for each new behaviour.

- [ ] T004 Write failing T-01 tests in `implementations/python/tests/test_goat.py` for six-field round trips, Alive, Eat, repeat conflict, reset from both states and relative revisions. Verify a changed field or incorrect delta is detected.
- [ ] T005 Implement the six properties and Eat and reset transitions in `implementations/python/goat.py`. Pass T-01 model cases and document the invariants.
- [ ] T006 Write failing T-06 tests in `implementations/python/tests/test_validation.py` using the design field table. Include Unicode scalar counts, image size versus valid content, filename, empty description and missing name. Test the specified type and range restrictions.
- [ ] T007 Implement server-side model validation in `implementations/python/goat.py`. Confirm malformed or prohibited changes leave the original object intact. Keep transport-specific checks at the boundary.
- [ ] T008 Write T-01 real SQLite tests in `implementations/python/tests/test_store.py` for initial seed, one row, bound name search, binary round-trip, interrupted update, fresh open and reset at a nonzero revision.
- [ ] T009 Implement `implementations/python/goat_store.py`. Bind values and commit the record plus revision atomically. Preserve previously stored data on restart. Rerun the real store tests, including rollback and old-photo retention.
- [ ] T010 Write failing T-04 and T-05 operation tests in `implementations/python/tests/test_operations.py`. Apply edits and valid and rejected photograph replacements while Alive and Eaten. Assert full before and after records.
- [ ] T011 Complete edit and upload operations in `implementations/python/goat.py` and `implementations/python/goat_store.py`. Make both transports use the same validation and write behaviour. Pass operation tests before wiring handlers.

## 3. US1 · Authentication, search and view · P1

Requires T011. First usable slice is an authenticated read and logout on the native host.

- [ ] T012 [US1] Write failing T-02 and T-03 tests in `implementations/python/tests/test_session.py` for anonymous denial, invalid credentials, login, exact search, absent result, photo read, logout, replay and expiry.
- [ ] T013 [US1] Configure `implementations/python/app.py` and `implementations/python/api.py` for session checks, login and logout. Test fresh, expired and logged-out Flask sessions using separate clients. Check replay of a saved pre-logout cookie at the server. Document how session invalidation survives the chosen worker topology without an external store.
- [ ] T014 [US1] Implement GET /api/goat, name search and GET /api/goat/photo in `implementations/python/api.py`. Verify image bytes and unchanged revisions with an actual HTTP client.
- [ ] T015 [US1] Write failing Playwright tests in `implementations/python/tests/test_browser_read.py` for the two page states, login errors, matching and absent search results, photograph, session isolation and logout.
- [ ] T016 [US1] Implement the corresponding controls and rendering in `implementations/python/templates/index.html` and `implementations/python/views.py`. Check signed-out content, escaped text and after-logout access. Run T-02 and T-03 on Gunicorn.

## 4. US2 · Eat and private reset · P1

Requires the authenticated slice. No test fixture marker handling belongs in this code.

- [ ] T017 [US2] Write HTTP and persistence cases in `implementations/python/tests/test_transitions.py` for Eat, 409 repeat, denied reset and successful private reset from each state. Check T-01 and T-08 using a fresh read.
- [ ] T018 [US2] Wire POST /api/goat/eat and POST /control/reset in `implementations/python/api.py` with route separation in `implementations/python/app.py`. Reject ordinary authority even on the private path. Preserve the photograph and evidence history.
- [ ] T019 [US2] Write failing T-07 tests in `implementations/python/tests/test_browser_eat.py` for Alive, Eat, refresh, repeat conflict, private reset from the harness and no public reset control.
- [ ] T020 [US2] Wire Eat and the alternate illustration in `implementations/python/templates/index.html` and `implementations/python/views.py`. Recheck the entire object across refresh, repeat and reset. Prove one increment per successful operation.

## 5. US3 · Edit and photographs · P2

Shares the page and API with US2. Finish those edits first. Use the two independent test files below in parallel if useful.

- [ ] T021 [P] [US3] Write red T-04 HTTP tests in `implementations/python/tests/test_edit.py` for PUT /api/goat, exact Unicode round-trip, empty description, invalid types, incomplete updates and attempts to edit read-only fields.
- [ ] T022 [P] [US3] Write red T-05 HTTP tests in `implementations/python/tests/test_photo.py` for multipart POST /api/goat/photo, both image formats, independent file and body limits, count, filename, invalid content and retained bytes. Use a distinct database.
- [ ] T023 [US3] After T021 and T022 implement both write handlers in `implementations/python/api.py`. Persist only validated fields. Verify both suites and the earlier read tests against the running application.
- [ ] T024 [US3] Write failing browser cases in `implementations/python/tests/test_browser_edit.py` covering save, upload, validation feedback, read-back through the API and the reverse direction.
- [ ] T025 [US3] Finish the page in `implementations/python/templates/index.html` and `implementations/python/views.py`. Use escaped Jinja output. Share the validation and persistence functions between views and API handlers. Open SQLite in the appropriate request scope, close it on teardown and use one on-disk fixture across the process restart test. Run T-04 and T-05 and the complete T-07 Chromium journey.
- [ ] T026 [US3] Add failing T-06 transport cases in `implementations/python/tests/test_limits.py`. Vary one HTTP limit at a time. Compare the field validator, native parser and host with an ordinary successful control. Include unsupported methods and content types.
- [ ] T027 [US3] Complete `implementations/python/app.py` and `implementations/python/api.py` validation. Exercise Werkzeug query and form multi-values before flattening them. Test repeated multipart fields, invalid encodings and duplicate JSON properties before a mapping loses the distinction. Compare Flask form limits and actual Gunicorn request limits. Record the actual rejecting layer and preserve the entire record after any denial.

## 6. US4 · Deployed evidence and comparison · P1

Requires the local workflows. Run comparison only on the isolated fixture. Use the independent origin log and distinguish incomplete evidence from failure.

- [ ] T028 [US4] Write failing observation tests in `implementations/python/tests/test_evidence.py` for input rejection, authorisation denial, successful mutation, application error, redaction, reset continuity and restart. Include a missing-record fixture.
- [ ] T029 [US4] Implement lifecycle logging in `implementations/python/app.py` and operation observations in `implementations/python/api.py` and `implementations/python/goat_store.py`. Register routes and lifecycle hooks in the Flask application. Bind correlation to the request context, record the final status and sanitise exception handling. Reconcile Gunicorn access records with application events. Record the worker instance handling each request. Correlate browser writes from `implementations/python/views.py` as well.
- [ ] T030 [US4] Add deployed checks to `implementations/python/tests/test_deployment.py` for host identity, restart, fixture preservation, restricted data paths and reset access. Check the successful control before testing denial.
- [ ] T031 [US4] Publish to a disposable target. Build a reproducible Python environment from the declared project and locked requirements. Launch the Flask application through Gunicorn with a private writable instance directory. Record worker configuration and access-log destination. Prove a restart changes process identity without replacing the fixture. Record verified commands in `implementations/python/README.md`. Perform the T-01 restart, T-02 replay and T-08 private access tests on the installed build.
- [ ] T032 [US4] Implement and run T-09 comparison tests in `implementations/python/tests/test_comparison.py`. Compare curl and Chromium observations with equivalent starting state and a new ID per operation. Submit the same Unicode edit as a Jinja form and JSON request. Compare a Flask test-client result with real Gunicorn behaviour for duplicate values and file-size limits. Correlate Gunicorn receipts independently.
- [ ] T033 [US4] Follow [T-10](../acceptance.md#does-the-goat-survive) with Trex. Retain step 5 and step 6 separately. Check negative controls and detection-only delivery. Restore enforcement, remove direct access and retest. Record result references in `specs/101-python/handoff-101.md`.

## 7. Verification, release and handoff

Local release work can proceed while an external lab check is pending. Keep deployment acceptance open until its own evidence exists.

- [ ] T034 Check `implementations/python/README.md` for clean build, configuration, credentials supplied out of band, restart, deployment, control-path policy, evidence collection, backup, restore and rollback. Document environment creation, dependency installation, pytest, the actual Gunicorn application target and Playwright Chromium invocation. Use Python naming conventions and isolate imported test configuration. Exercise the instructions on an isolated clean target.
- [ ] T035 Implement the [matrix](../control-matrix.json) checks in `implementations/python/tests/test_assurance.py` for 101-python. Resolve 107 IDs and 30 work orders. Produce the scoped evidence checklist and reader with passing and failing fixtures. Test missing, duplicate, stale, wrong-build and newly applicable cases. Keep host responsibilities separate from application tests.
- [ ] T036 SEC-01 · Create the clean package from `implementations/python/pyproject.toml`. Freeze dependency inputs, runtime and release digest, generate the SBOM and verify MIT metadata, dependency notices and root LICENSE. Record any site-owned runtime separately.
- [ ] T037 SEC-02 · Review `implementations/python/` and run redacted secret, source and dependency checks. Use Python static checks and an audit of the resolved Python dependencies. Include Gunicorn, Flask, Werkzeug, image handling and the linked SQLite runtime. Inspect validation, logging, database binding and control authorisation.
- [ ] T038 SEC-03 · Scan the complete staged distribution and rendered settings for Gunicorn. Reconcile scanner coverage and advisory freshness against the inventory. Verify listeners, private files and privileges on the candidate.
- [ ] T039 SEC-04 · Record and fix every confirmed finding in its originating file under `implementations/python/`. Remove unused affected dependencies. Keep unresolved findings visible with owners and original evidence.
- [ ] T040 SEC-05 · For each verified defect add a regression under `implementations/python/tests/`. Demonstrate red then green. Rebuild, repeat SEC-01 through SEC-04 and rerun T-01 through T-10 and recovery checks for changed candidates.
- [ ] T041 SEC-06 · Implement the same verification command locally and in `.github/workflows/goat-python.yml`. Test the negative release fixtures in [release checks](../acceptance.md#release-checks). Bind the decision to the exact tested artefact and confirm deployed identity.
- [ ] T042 Review [checklist](checklist.md). Reconcile unchecked or failed work and update `specs/101-python/handoff-101.md` and the 101-python row in `status.md`. Report build readiness, integration and site evidence separately.
