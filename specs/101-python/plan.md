# 101-python · Implementation plan

[Specification](spec.md) · [Principles](constitution-part.md) · [Execution list](tasks.md) · [Common acceptance](../acceptance.md)

## Technical context

| Area | Choice |
|---|---|
| Application | Python, Flask, Jinja, Werkzeug, Flask sessions and SQLite |
| Runtime | Gunicorn |
| Testing | pytest, real SQLite, curl, isolated Playwright Chromium and independent origin observations |
| Deliverable | One application, local tests and instructions in `implementations/python/` |
| Design scope | Eight workflows, seven browser operations, one private reset, one database row |
| Release | One independently verified package and feature-specific CI job in `.github/workflows/goat-python.yml` |

## Planned file layout

Paths below are relative to `implementations/python/`. These are implementation destinations. Start from the existing tree if present. Keep any equivalent paths documented in the handoff. The database path is a runtime location.

| Path | Responsibility |
|---|---|
| `pyproject.toml` | Build definition and dependency inputs |
| `app.py` | Bootstrap, host configuration and observation boundaries |
| `goat.py` | Goat data, validation and state transitions |
| `goat_store.py` | Parameterised SQLite access, transaction and fixture restoration |
| `api.py` | HTTP binding, session checks, status mapping and private reset restriction |
| `templates/index.html` | Signed-out and authenticated views on one native page |
| `views.py` | Browser events and rendering |
| `instance/goat.db` | Private deployment data, never a tracked fixture with live state |
| `tests/` | Unit, integration, deployment and browser checks |
| `README.md` | Independent build, deployment and recovery procedures |

## Constitution check

Check before implementation and again after the first deployed workflow.

| Principle | Design response | Verification |
|---|---|---|
| Native application | Use Jinja-rendered forms, Flask sessions and Werkzeug request processing. Exercise a real Gunicorn deployment separately from the Flask test client. | T-07, T-09 |
| Atomic state | Both interfaces call the same business operations. SQLite commits the row and revision together. | T-01, T-04, T-05, T-08 |
| Private control | Separate management authorisation and path restrictions. No marker interpretation in application code. | T-08, T-10 |
| Real runtime | Gunicorn with independent origin observations and a known working comparison path. | T-09, T-10 |

Dependencies flow from the HTTP and page handlers to the business operations and local persistence. The model has no dependency on HTTP, the test runner, other implementations or OpenWAF. Use only the dependencies needed for the selected stack. Keep implementation paths, tests and runtime state independent.

## Implementation sequence

1. **Initialise.** Read the status and handoff, inventory the available toolchain, verify the target and select supported dependencies with reproducible versions. Use a separate fixture root. Document environment creation, dependency installation, pytest, the actual Gunicorn application target and Playwright Chromium invocation. Use Python naming conventions and isolate imported test configuration.
2. **Data first.** Write pytest tests before the model. Round-trip all six fields, exercise Unicode scalar and byte boundaries separately, verify Eat and reset from both states and check immutable fields. Use an isolated on-disk database. Verify rollback after an interrupted update and persistence after reopen. Bind query parameters.
3. **Application operations.** Put validation and transition rules behind both entry points. Check edit and upload in both states. Validate image content before committing. Reject an already eaten goat without incrementing. Restore seed values without rewinding the revision.
4. **HTTP.** Exercise every operation in the [API table](spec.md#interface) against the running host. Test fresh, expired and logged-out Flask sessions using separate clients. Check replay of a saved pre-logout cookie at the server. Document how session invalidation survives the chosen worker topology without an external store. Enforce a private reset boundary separately from the normal session. Test denial at both the access path and the application authorisation check.
5. **Native page.** Use escaped Jinja output. Share the validation and persistence functions between views and API handlers. Open SQLite in the appropriate request scope, close it on teardown and use one on-disk fixture across the process restart test. Test each control before the full Chromium journey. Use stable selectors and the same observable outcomes as the API. Ensure reset is absent from the user interface.
6. **Observability.** Register routes and lifecycle hooks in the Flask application. Bind correlation to the request context, record the final status and sanitise exception handling. Reconcile Gunicorn access records with application events. Record the worker instance handling each request. Never infer missing origin traffic from an empty application log. Record completeness and use a test-side receipt observation if server logs are insufficient.
7. **Deployment.** Build a reproducible Python environment from the declared project and locked requirements. Launch the Flask application through Gunicorn with a private writable instance directory. Record worker configuration and access-log destination. Prove a restart changes process identity without replacing the fixture. Verify least-privilege data access and prevent public retrieval of the SQLite database. Document rollback with an approved matching build, configuration and consistent database snapshot. Recheck identity and access restrictions.
8. **Comparison and release.** Submit the same Unicode edit as a Jinja form and JSON request. Compare a Flask test-client result with real Gunicorn behaviour for duplicate values and file-size limits. Correlate Gunicorn receipts independently. Run the [shared trial](../acceptance.md#does-the-goat-survive). Apply [release checks](../acceptance.md#release-checks). Use Python static checks and an audit of the resolved Python dependencies. Include Gunicorn, Flask, Werkzeug, image handling and the linked SQLite runtime.

## Decisions to carry into implementation

| Area | Owner and action | Consequence |
|---|---|---|
| Shared cases | Design owner and Trex maintainer confirm fixture bytes, text and selector names. Use the same inputs for equivalent cross-language trials. | No parity claim until the fixture and selectors agree. |
| NEEDS CLARIFICATION · search | Design owner resolves partial and case matching, empty-query semantics and exact no-result API representation. Test an exact stored value and a clearly unrelated value independently. | Do not infer matching rules from a SQLite collation or framework default. |
| NEEDS CLARIFICATION · validation | Design owner resolves unspecified whitespace, duplicate-value outcomes and behaviour at the revision ceiling. Treat proposed limits as test targets pending confirmation. | Preserve proven constraints and record unconfirmed cases separately. Never silently wrap or reset the counter. |
| Environment | Operator supplies the exact bindings, test credentials, reset mechanism, session lifetime, correlation transport, expected denial and maximum evidence delay. | Keep affected live tests pending until the required fixture exists. Never weaken the private path to get a pass. |
| Host evidence | Implementer verifies the actual server can distinguish receipt from invocation for each test. | If a pre-handler observation is missing, record the gap and mark attribution inconclusive. |

Record decisions affecting other implementations in the [shared design](../../design/Goat-design.md) through review. Existing settled design choices stay intact. OpenAPI output is optional and adds no build dependency across languages.
