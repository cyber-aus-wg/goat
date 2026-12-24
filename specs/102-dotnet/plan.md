# 102-dotnet · Implementation plan

[Specification](spec.md) · [Principles](constitution-part.md) · [Execution list](tasks.md) · [Common acceptance](../acceptance.md)

## Technical context

| Area | Choice |
|---|---|
| Application | C#, Razor Pages, Minimal API, cookie authentication and SQLite |
| Runtime | Kestrel |
| Testing | xUnit, real SQLite, curl, isolated Playwright Chromium and independent origin observations |
| Deliverable | One application, local tests and instructions in `implementations/dotnet/` |
| Design scope | Eight workflows, seven browser operations, one private reset, one database row |
| Release | One independently verified package and feature-specific CI job in `.github/workflows/goat-dotnet.yml` |

## Planned file layout

Paths below are relative to `implementations/dotnet/`. These are implementation destinations. Start from the existing tree if present. Keep any equivalent paths documented in the handoff. The database path is a runtime location.

| Path | Responsibility |
|---|---|
| `CyberAus.Goat.csproj` | Build definition and dependency inputs |
| `Program.cs` | Bootstrap, host configuration and observation boundaries |
| `appsettings.json` | Non-secret host settings |
| `Goat.cs` | Goat data, validation and state transitions |
| `GoatStore.cs` | Parameterised SQLite access, transaction and fixture restoration |
| `GoatEndpoints.cs` | HTTP binding, session checks, status mapping and private reset restriction |
| `Pages/Index.cshtml` | Signed-out and authenticated views on one native page |
| `Pages/Index.cshtml.cs` | Browser events and rendering |
| `data/goat.db` | Private deployment data, never a tracked fixture with live state |
| `CyberAus.Goat.Tests/` | Unit, integration, deployment and browser checks |
| `README.md` | Independent build, deployment and recovery procedures |

Keep the test project separate from the web build. Exclude its sources and outputs from application compilation and publishing, including default recursive project globs. Check the staged site for test binaries and test configuration.

## Constitution check

Check before implementation and again after the first deployed workflow.

| Principle | Design response | Verification |
|---|---|---|
| Native application | Host one Razor Page and the Minimal API in the same application. Exercise native Razor form handling and the JSON endpoints separately on Kestrel. | T-07, T-09 |
| Atomic state | Both interfaces call the same business operations. SQLite commits the row and revision together. | T-01, T-04, T-05, T-08 |
| Private control | Separate management authorisation and path restrictions. No marker interpretation in application code. | T-08, T-10 |
| Real runtime | Kestrel with independent origin observations and a known working comparison path. | T-09, T-10 |

Dependencies flow from the HTTP and page handlers to the business operations and local persistence. The model has no dependency on HTTP, the test runner, other implementations or OpenWAF. Use only the dependencies needed for the selected stack. Keep implementation paths, tests and runtime state independent.

## Implementation sequence

1. **Initialise.** Read the status and handoff, inventory the available toolchain, verify the target and select supported dependencies with reproducible versions. Use a separate fixture root. Record the selected target framework and exact dotnet restore, build, test, publish and launch commands. Verify the assembly and root namespace CyberAus.Goat and test assembly CyberAus.Goat.Tests.
2. **Data first.** Write xUnit tests before the model. Round-trip all six fields, exercise Unicode scalar and byte boundaries separately, verify Eat and reset from both states and check immutable fields. Use an isolated on-disk database. Verify rollback after an interrupted update and persistence after reopen. Bind query parameters.
3. **Application operations.** Put validation and transition rules behind both entry points. Check edit and upload in both states. Validate image content before committing. Reject an already eaten goat without incrementing. Restore seed values without rewinding the revision.
4. **HTTP.** Exercise every operation in the [API table](spec.md#interface) against the running host. Configure the cookie authentication path for the page and Minimal API. Test HTML navigation separately from API 401/403 outcomes. Check invalidation of the previously issued ticket on logout, including after host restart. Enforce a private reset boundary separately from the normal session. Test denial at both the access path and the application authorisation check.
5. **Native page.** Use the Razor PageModel for native submissions. Keep binding restricted to the editable fields. Map Minimal API operations to the same model and store. Place the SQLite file outside public web assets. Use application configuration for non-secret settings. Test each control before the full Chromium journey. Use stable selectors and the same observable outcomes as the API. Ensure reset is absent from the user interface.
6. **Observability.** Compose routes, page services, cookie authentication and request correlation in Program.cs. Identify the running host on startup. Distinguish Kestrel transport observations from application middleware and handler invocation, including early rejections. Never infer missing origin traffic from an empty application log. Record completeness and use a test-side receipt observation if server logs are insufficient.
7. **Deployment.** Restore and publish the web project externally. Run the published output on Kestrel using the selected supported .NET runtime. Confirm the effective listener, service identity and data path. Restart Kestrel without replacing the SQLite database. Verify least-privilege data access and prevent public retrieval of the SQLite database. Document rollback with an approved matching build, configuration and consistent database snapshot. Recheck identity and access restrictions.
8. **Comparison and release.** Round-trip a Razor edit through a Minimal API read and a JSON edit through a fresh page load. Compare Kestrel early rejection evidence with application validation and verify that API authentication failures retain the expected status. Run the [shared trial](../acceptance.md#does-the-goat-survive). Apply [release checks](../acceptance.md#release-checks). Use .NET security analysers, NuGetAuditMode=all and review of the published runtime, transitive dependencies, Razor assets and native SQLite library.

## Decisions to carry into implementation

| Area | Owner and action | Consequence |
|---|---|---|
| Shared cases | Design owner and Trex maintainer confirm fixture bytes, text and selector names. Use the same inputs for equivalent cross-language trials. | No parity claim until the fixture and selectors agree. |
| NEEDS CLARIFICATION · search | Design owner resolves partial and case matching, empty-query semantics and exact no-result API representation. Test an exact stored value and a clearly unrelated value independently. | Do not infer matching rules from a SQLite collation or framework default. |
| NEEDS CLARIFICATION · validation | Design owner resolves unspecified whitespace, duplicate-value outcomes and behaviour at the revision ceiling. Treat proposed limits as test targets pending confirmation. | Preserve proven constraints and record unconfirmed cases separately. Never silently wrap or reset the counter. |
| Environment | Operator supplies the exact bindings, test credentials, reset mechanism, session lifetime, correlation transport, expected denial and maximum evidence delay. | Keep affected live tests pending until the required fixture exists. Never weaken the private path to get a pass. |
| Host evidence | Implementer verifies the actual server can distinguish receipt from invocation for each test. | If a pre-handler observation is missing, record the gap and mark attribution inconclusive. |

Record decisions affecting other implementations in the [shared design](../../design/Goat-design.md) through review. Existing settled design choices stay intact. OpenAPI output is optional and adds no build dependency across languages.
