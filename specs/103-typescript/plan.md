# 103-typescript · Implementation plan

[Specification](spec.md) · [Principles](constitution-part.md) · [Execution list](tasks.md) · [Common acceptance](../acceptance.md)

## Technical context

| Area | Choice |
|---|---|
| Application | TypeScript, Express, HTML forms, session middleware, Node.js and SQLite |
| Runtime | Node.js |
| Testing | a TypeScript-compatible test runner, real SQLite, curl, isolated Playwright Chromium and independent origin observations |
| Deliverable | One application, local tests and instructions in `implementations/typescript/` |
| Design scope | Eight workflows, seven browser operations, one private reset, one database row |
| Release | One independently verified package and feature-specific CI job in `.github/workflows/goat-typescript.yml` |

## Planned file layout

Paths below are relative to `implementations/typescript/`. These are implementation destinations. Start from the existing tree if present. Keep any equivalent paths documented in the handoff. The database path is a runtime location.

| Path | Responsibility |
|---|---|
| `package.json` | Build definition and dependency inputs |
| `src/server.ts` | Bootstrap, host configuration and observation boundaries |
| `src/Goat.ts` | Goat data, validation and state transitions |
| `src/GoatStore.ts` | Parameterised SQLite access, transaction and fixture restoration |
| `src/api.ts` | HTTP binding, session checks, status mapping and private reset restriction |
| `views/index.html` | Signed-out and authenticated views on one native page |
| `src/views.ts` | Browser events and rendering |
| `data/goat.db` | Private deployment data, never a tracked fixture with live state |
| `tests/` | Unit, integration, deployment and browser checks |
| `README.md` | Independent build, deployment and recovery procedures |

## Constitution check

Check before implementation and again after the first deployed workflow.

| Principle | Design response | Verification |
|---|---|---|
| Native application | Serve a single HTML form page from Express. Exercise the running compiled application with native URL-encoded form, JSON and multipart processing. | T-07, T-09 |
| Atomic state | Both interfaces call the same business operations. SQLite commits the row and revision together. | T-01, T-04, T-05, T-08 |
| Private control | Separate management authorisation and path restrictions. No marker interpretation in application code. | T-08, T-10 |
| Real runtime | Node.js with independent origin observations and a known working comparison path. | T-09, T-10 |

Dependencies flow from the HTTP and page handlers to the business operations and local persistence. The model has no dependency on HTTP, the test runner, other implementations or OpenWAF. Use only the dependencies needed for the selected stack. Keep implementation paths, tests and runtime state independent.

## Implementation sequence

1. **Initialise.** Read the status and handoff, inventory the available toolchain, verify the target and select supported dependencies with reproducible versions. Use a separate fixture root. Record the runtime and package manager versions, lockfile, type check, compile, test and production launch commands. Document the chosen runner and execute the packaged JavaScript, not a development-only server.
2. **Data first.** Write a TypeScript-compatible test runner tests before the model. Round-trip all six fields, exercise Unicode scalar and byte boundaries separately, verify Eat and reset from both states and check immutable fields. Use an isolated on-disk database. Verify rollback after an interrupted update and persistence after reopen. Bind query parameters.
3. **Application operations.** Put validation and transition rules behind both entry points. Check edit and upload in both states. Validate image content before committing. Reject an already eaten goat without incrementing. Restore seed values without rewinding the revision.
4. **HTTP.** Exercise every operation in the [API table](spec.md#interface) against the running host. Check Express session authorisation before protected handlers. Verify logout invalidates the saved session at the server and clears the cookie. Exercise expiry and restart with the selected session mechanism. Enforce a private reset boundary separately from the normal session. Test denial at both the access path and the application authorisation check.
5. **Native page.** Use runtime validation for parsed data even when its declared TypeScript type is correct. Render escaped form values and bind only the editable fields. Ensure an asynchronous error cannot send success before the SQLite commit or invoke the operation twice. Test each control before the full Chromium journey. Use stable selectors and the same observable outcomes as the API. Ensure reset is absent from the user interface.
6. **Observability.** Set instance identity at Node.js startup. Collect HTTP server observations independently of Express handlers. Place correlation before request parsing. Record response completion, aborted requests and parser failures without logging bodies. Never infer missing origin traffic from an empty application log. Record completeness and use a test-side receipt observation if server logs are insufficient.
7. **Deployment.** Install locked dependencies and compile TypeScript externally. Stage the runtime output, production dependencies, HTML and image assets for Node.js. Verify native database binding compatibility, private writable storage, cold start and restart without reseeding. Verify least-privilege data access and prevent public retrieval of the SQLite database. Document rollback with an approved matching build, configuration and consistent database snapshot. Recheck identity and access restrictions.
8. **Comparison and release.** Run the compiled output under Node.js. Compare form, JSON and multipart middleware behaviour, including repeated values. Distinguish a server-level request rejection from an Express parser error and a handler rejection. Run the [shared trial](../acceptance.md#does-the-goat-survive). Apply [release checks](../acceptance.md#release-checks). Run TypeScript static security checks and audit direct and transitive dependencies from the lockfile. Compare the production install with the inventory, including the multipart parser and native SQLite binding.

## Decisions to carry into implementation

| Area | Owner and action | Consequence |
|---|---|---|
| Shared cases | Design owner and Trex maintainer confirm fixture bytes, text and selector names. Use the same inputs for equivalent cross-language trials. | No parity claim until the fixture and selectors agree. |
| NEEDS CLARIFICATION · search | Design owner resolves partial and case matching, empty-query semantics and exact no-result API representation. Test an exact stored value and a clearly unrelated value independently. | Do not infer matching rules from a SQLite collation or framework default. |
| NEEDS CLARIFICATION · validation | Design owner resolves unspecified whitespace, duplicate-value outcomes and behaviour at the revision ceiling. Treat proposed limits as test targets pending confirmation. | Preserve proven constraints and record unconfirmed cases separately. Never silently wrap or reset the counter. |
| Environment | Operator supplies the exact bindings, test credentials, reset mechanism, session lifetime, correlation transport, expected denial and maximum evidence delay. | Keep affected live tests pending until the required fixture exists. Never weaken the private path to get a pass. |
| Host evidence | Implementer verifies the actual server can distinguish receipt from invocation for each test. | If a pre-handler observation is missing, record the gap and mark attribution inconclusive. |

Record decisions affecting other implementations in the [shared design](../../design/Goat-design.md) through review. Existing settled design choices stay intact. OpenAPI output is optional and adds no build dependency across languages.
