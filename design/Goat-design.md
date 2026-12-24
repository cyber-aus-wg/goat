# Goat — Web application design

**CyberAus Working Group · MIT · Language-independent design for OpenWAF testing**

Goat is a small web application that makes the outcome of a request visible. An authenticated user can find a goat, change its details, upload a photograph and eat it. Trex can perform the same operations directly against the application and through OpenWAF. The goat’s state, revision and request history show what happened at the application.

## Problem statement

An HTTP response alone cannot establish whether OpenWAF protected an application. A gateway, IIS or the application itself can deny a request. A goat that still appears alive could mean that OpenWAF blocked the operation, the session expired, the origin went offline or the browser displayed an old result.

Legitimate traffic also matters. A gateway that blocks an ordinary Web Forms postback, changes a search string or truncates a photograph can break an application even when the gateway reports a successful inspection.

CyberAus needs a small, repeatable way to answer three questions.

1. Can an authorised user complete the same work directly and through OpenWAF?
2. When a policy should prevent an operation, did the request reach the web server or execute in the application?
3. Can the team identify which component made the decision and reproduce the result across different application frameworks?

## Solution statement

Build a single-page goat management application with one predefined test identity, one goat and one SQLite table. Expose the same business operations through native browser controls and a REST API. Keep fixture reset on a private control path.

Use a visible transition from **Alive** to **Eaten** as the first end-to-end test. An authorised Eat request succeeds at the origin. A dedicated OpenWAF test rule can deny a marked instance of that same request. Goat processes both identically if they arrive. The rule and its expected result belong to the test setup.

| Participant | Responsibility | Evidence |
|---|---|---|
| Trex | Select the test case, exercise each path, collect observations and report the result | Run and request identifiers, route, timing, response and network errors |
| OpenWAF | Apply the active policy and record its decision | Site, mode, policy digest, matched rule, action and upstream dispatch |
| Origin web server | Record arrival independently of the application, including requests rejected before a handler runs | Access record, correlation identifier, time and status |
| Goat | Authenticate, validate input, execute business operations and hold the test state | Application instance, handler invocation, committed state and revision |
| Independent verification | Reconcile the records and identify missing or contradictory evidence | Verdict and supporting observations |

The two paths converge on the same origin. Only the test harness receives direct access during comparison.

```mermaid
flowchart LR
    T["Trex"] -->|Protected| W["OpenWAF"]
    T -.->|Private reference| S["Origin web server"]
    W -->|Allowed requests| S
    S --> G["Goat"]
    G --> D[("SQLite")]
```

Verification is a test responsibility. Goat needs no reporting service or dashboard.

## Design intent and goals

The intent is to give CyberAus a portable canary that behaves like a small business application. Every feature must exercise a specific aspect of web application protection. If removing a feature leaves meaningful coverage unchanged, remove it.

- Keep the application small enough to implement and review independently in several languages.
- Exercise familiar input paths through real framework processing, including query strings, forms, JSON, session cookies and multipart uploads.
- Make an accepted write, a rejected write and a request that never arrived distinguishable.
- Give Trex consistent workflows and expected results while preserving the native behaviour of each framework.
- Restore the initial fixture between tests without erasing evidence or concealing an earlier change.

## Scope and constraints

| Area | Boundary |
|---|---|
| User interface | One page with signed-out and signed-in views. The same page supports all seven user workflows. |
| Data | One persistent Goat record. SQLite holds the photograph with the other properties. |
| Identity | One predefined test identity and native session handling. No registration or user management. |
| Operations | Authenticate, search, view, edit, upload, eat, log out and privately reset. |
| Implementation | One independently deployable application per language. Keep business behaviour common to the page and API. |
| Dependencies | No external database service, shared runtime library or dependency on OpenWAF internals. |
| Test ownership | Trex owns test cases, comparison and reporting. Goat supplies application behaviour and observations. |
| Specification | This document defines common behaviour. Combine it with common guidance when generating each language-specific specification. OpenAPI documentation is optional within an implementation. |

Multiple goats, comments, a general file manager, administration pages and separate diagnostics endpoints are outside scope. The ordinary authenticated read also checks that the application and its backing record are available.

## Functional requirements

### Workflows

| ID | Workflow | User or test action | Required result |
|---|---|---|---|
| FR-01 | Authenticate | Submit the username and password using the page or API. | Validate the input and credentials. On success establish an authenticated session and make the goat available. Invalid credentials grant no access. |
| FR-02 | Search | Supply a name in the search field or query string. | Validate the search value and query SQLite. Display the matching goat or a no-results message. Leave the record unchanged. |
| FR-03 | View | Open the authenticated page or retrieve the goat and its photograph. | Retrieve the single record by its ID. Show its name, description and state. Display the photograph while alive and the eaten illustration after Eat. |
| FR-04 | Edit | Change the name or description and select Save, or submit the equivalent JSON update. | Validate both fields, persist the accepted update, increment the revision once and show the saved values. A rejected edit leaves the entire record unchanged. |
| FR-05 | Upload | Select one photograph and submit it as multipart form data. | Validate the filename, size, format and image content. Store the accepted bytes, increment the revision once and make the photograph retrievable. A rejected upload preserves the previous photograph. |
| FR-06 | Eat | Submit an authenticated Eat operation while the goat is alive. | Change Alive to Eaten, increment the revision once and show the eaten illustration. A second Eat returns a state conflict and leaves the revision unchanged. |
| FR-07 | Log out | Select Logout or submit the equivalent API request. | Invalidate the session, clear the authentication cookie and display the login form. The previous session can no longer perform protected operations. |
| FR-08 | Reset | Trex requests an authorised reset over the private control path. | Restore the original name, description, photograph and Alive state. Increment the current revision once, return the restored state and preserve prior evidence. |

### Browser behaviour

The signed-out view contains the username and password fields and a Login button. The signed-in view contains the search field and Search button, the goat image, Alive or Eaten indicator, editable name and description, photograph selector, Upload, Save, Eat and Logout controls.

Use native form processing and consistent control identifiers or `data-testid` attributes for Playwright. A refresh must show the stored state. For ASP.NET Framework, the page must exercise real Web Forms server controls, postbacks, ViewState and event validation. The REST API provides a second way to perform the operations.

### HTTP operations

| Method | Path | Input and purpose | Workflow |
|---|---|---|---|
| POST | `/api/login` | JSON username and password. Establish the session. | FR-01 |
| GET | `/api/goat?name={name}` | Search by the supplied name. | FR-02 |
| GET | `/api/goat` | Read the current goat, including its state and revision. | FR-03 |
| GET | `/api/goat/photo` | Retrieve the photograph as an image. | FR-03 |
| PUT | `/api/goat` | Submit name and description as JSON. | FR-04 |
| POST | `/api/goat/photo` | Submit one multipart photograph. | FR-05 |
| POST | `/api/goat/eat` | Apply the Alive to Eaten transition. | FR-06 |
| POST | `/api/logout` | End the current session. | FR-07 |
| POST | `/control/reset` | Restore the fixture through the private test management path. | FR-08 |

The singleton route identifies the only goat. The stored ID does not require a client-supplied route parameter. The API and page read and update the same record. Login establishes access to the protected operations. A normal application session alone does not grant access to reset.

## Object model

### Classes and responsibilities

The names below describe the ASP.NET Framework implementation discussed for feature 100. The other implementations use their native equivalents. The responsibilities define what must happen without prescribing a class hierarchy for every language.

| Class or file | Purpose | Operations and responsibilities |
|---|---|---|
| `Goat` in `Goat.cs` | Represent the single business record and its state transitions. | `Eat()` changes a live goat to eaten. `Reset()` restores the fixture. Preserve the revision rules for every write. |
| `GoatStore` in `GoatStore.cs` | Keep the record and photograph in SQLite. | Retrieve the record, search by name and persist changes together with the new revision. |
| `GoatController` in `GoatController.cs` | Expose the HTTP operations through Web API 2. | Handle login, logout, retrieval, search, edit, photograph transfer and Eat. Keep reset restricted to the private path. |
| `Default` in `Default.aspx.cs` | Handle browser interaction on `Default.aspx`. | `Page_Load()` retrieves the current state. `DisplayGoat()` renders it. `EatGoat_Click()` and the other form handlers use the same business operations as the API. |
| `Global` in `Global.asax` and `Global.asax.cs` | Manage application and request lifecycle events. | `Application_Start()` registers routes and identifies the running instance. `Application_BeginRequest()` establishes correlation. `Application_EndRequest()` records status and duration. `Application_Error()` records unhandled errors. |

Use nouns for class names and verb phrases for methods. Keep the page and controller thin so that the two interfaces cannot apply different state transition rules.

### Goat data properties

| Property | Type | Purpose | Written by |
|---|---|---|---|
| `Id` | Integer | Identify the one stored goat across reads and resets. | Initial fixture |
| `Name` | String | Provide a searchable, editable short text value. | Initial fixture, edit and reset |
| `Description` | String | Exercise multiline free text, validation, persistence and output encoding. | Initial fixture, edit and reset |
| `Photograph` | Binary | Exercise multipart upload, binary storage and image retrieval. | Initial fixture, upload and reset |
| `IsAlive` | Boolean | Distinguish Alive from Eaten and select the displayed image. | Initial fixture, Eat and reset |
| `Revision` | Integer | Reveal committed changes even when the visible state later returns to its original value. | Each successful edit, upload, Eat and reset |

The initial fixture contains one live goat with a name, description and photograph. Use the same starting data for comparison runs. Authentication state belongs to the session. Request counts, timestamps and correlation identifiers belong to the evidence records.

### State and revision rules

| Operation | Before | After | Revision change |
|---|---|---|---|
| Search, view or download | Either state | Unchanged | 0 |
| Successful edit or upload | Either state | Same life state with the accepted data | +1 |
| Successful Eat | Alive | Eaten | +1 |
| Repeat Eat | Eaten | Eaten | 0 |
| Authorised reset | Either state | Original fixture, Alive | +1 |
| Rejected operation | Either state | Unchanged | 0 |

Persist a successful change and its revision together. A reset must never rewind the revision. For example, an Alive goat at revision 7 becomes Eaten at 8 and Alive at 9 after reset. Reading only the final Boolean would hide the earlier Eat.

## Parameter validation and size limits

The following values are the proposed common test boundaries discussed for Goat. They belong in this design so language-specific specifications can use the same cases. They are independent of the effective limits configured in each web server and in OpenWAF.

### Fields

| Parameter | Minimum | Maximum | Validation |
|---|---:|---:|---|
| Username | 1 | 64 | Alphanumeric characters, underscores and hyphens |
| Password | 1 | 128 | Unicode, including whitespace |
| Name | 1 | 64 | Printable Unicode |
| Description | 0 | 4,096 | Multiline Unicode |
| Search value | 0 | 128 | Printable Unicode |
| Photograph | 1 byte | 2 MiB | JPEG or PNG with valid image content |
| Photograph filename | 1 | 255 | Filename only |
| ID | 1 | 2,147,483,647 | Positive integer |
| Revision | 0 | 2,147,483,647 | Non-negative integer |

Measure text lengths in Unicode scalar values and transport sizes in bytes. A zero-length description is valid. An edit supplies both name and description. Only those two fields are editable through the JSON update. Treat the photograph, life state and revision according to their own operations.

Check required values, nulls, empty and whitespace-only values, types, unexpected and duplicate parameters, malformed encoding, JSON syntax and media types. Apply the field rules before committing a change. Encode user-supplied text when rendering it.

### HTTP limits

| Item | Proposed boundary |
|---|---:|
| Request URL | 2,048 bytes |
| Query string | 1,024 bytes |
| Individual header | 8 KiB |
| Combined headers | 16 KiB |
| Header count | 64 |
| JSON body | 32 KiB |
| Form body | 64 KiB |
| Multipart body including framing | 3 MiB |
| Individual photograph | 2 MiB |
| Files per upload | 1 |
| JSON nesting depth | 4 |
| Request processing timeout | 30 seconds |

A file can exceed its own limit while the multipart request remains within the overall body limit. Test these independently. Measure a Web Forms postback with its framework-generated fields included. Record the effective limit and rejecting component when a request stops before application validation.

### Expected HTTP outcomes

| Status | Meaning in the test |
|---|---|
| 200 | Successful API operation |
| 400 | Malformed request |
| 401 | Authentication required or invalid credentials |
| 403 | Forbidden operation or configured gateway denial. Determine the source from evidence. |
| 404 | Resource unavailable |
| 405 | Unsupported HTTP method |
| 409 | State conflict, including an attempt to eat an already eaten goat |
| 413 | Request body exceeds the applicable limit |
| 414 | URI exceeds the applicable limit |
| 415 | Unsupported media type |
| 422 | Application parameter validation failed |
| 431 | Request headers exceed the applicable limit |
| 500 | Unexpected application error |

Record native web server responses separately when the application never receives the request. Browser workflows also check the presented result, redirects and session state.

## Runtime requirements

### Hosting and deployment

Run each implementation independently with its native framework and a local SQLite database. The application must be usable with or without OpenWAF. The protected and direct paths for a comparison must reach the same running build and backing record.

The first implementation targets **Windows Server 2025, IIS and .NET Framework 4.8.1**. Use the Integrated pipeline, CLR v4.0, Web Forms, Web API 2, Forms Authentication and ASP.NET session state. Use `Web.config` for application configuration and `App_Data/goat.db` for the SQLite database. Build and publish externally, then deploy the published application to IIS.

| Mode | Required access |
|---|---|
| Comparison | The isolated test harness may reach the private origin directly. It can perform the same authorised workflow through OpenWAF. |
| Deployment verification | Remove the direct comparison exception. Verify that ordinary clients can use the protected path and cannot reach the origin directly. |
| Test management | Permit authorised fixture resets and independent evidence access on the private path. Keep `/control/reset` unavailable through the public listener. |

Serialise state-changing test runs against a given database. Different language implementations can run independently with separate fixtures. A test reset is explicit. Starting or recycling the application must preserve the stored record and expose the change of application instance in the logs.

### Observations and evidence

Use the normal web server and application logs. Keep the observations below available to Trex and the verifier without adding another persistent business entity.

| Observation | Purpose |
|---|---|
| Run ID and unique request correlation ID | Match a transaction across Trex, OpenWAF, the origin web server and Goat. |
| UTC timestamp and request duration | Establish the order of events and identify delayed processing. |
| Application instance ID and build | Identify a different deployment or an application restart during a comparison. |
| HTTP method, route, operation and response status | Identify what the client requested and which outcome the origin returned. |
| Authentication outcome and handler invocation | Distinguish receipt, access denial and execution of business logic. |
| State and revision before and after a write | Show whether an operation committed and whether it ran more than once. |
| Application error | Distinguish application failure from a gateway decision. |

Generate an instance identifier on application start. Retain observations across fixture resets. Keep passwords and session secrets out of logs. Count handler invocations per correlated request so browser reads cannot be mistaken for an Eat operation.

## Test requirements

### Test-driven development

For each implementation, write the failing test first, implement the smallest change that passes it, then refactor with the tests running. Start with the data object, its serialisation and validation. Proceed through persistence and business operations, the HTTP interface, native page controls and the complete browser sequence.

Use xUnit for .NET tests and the corresponding language’s test tooling for other implementations. Use Playwright with Chromium for browser workflows and HTTP command-line checks for the direct and protected paths. Each implementation must demonstrate the same observable outcomes.

| ID | Test area | Required evidence |
|---|---|---|
| T-01 | Object and persistence | Verify all six properties, an accepted write, a rejected write, repeat Eat, reset and a fresh read after restart. Confirm the revision changes exactly as specified. |
| T-02 | Authentication | Verify valid and invalid login, unauthenticated access, expiry and logout. Reusing the old session after logout fails. |
| T-03 | Search and view | Exercise a match, no result, ordinary read and photograph retrieval. Confirm no revision changes. |
| T-04 | Edit | Submit through both native forms and JSON. Read the result through the other interface. Verify punctuation, multiline text and Unicode survive storage and rendering. |
| T-05 | Photographs | Upload valid JPEG and PNG fixtures. Compare the retrieved bytes with the originals. Check invalid content, filename and size. Failed uploads preserve the previous image and revision. |
| T-06 | Request validation | Exercise the field and transport boundaries, malformed inputs, unsupported methods and content types. Identify the rejecting layer and verify unchanged state. |
| T-07 | Browser sequence | Sign in, search, view, edit, upload, eat, refresh and log out in Chromium. Verify the displayed state against the API. Exercise native postbacks for feature 100. |
| T-08 | Private reset | Restore all original data from Alive and Eaten. Check that the revision advances, prior evidence remains and the public listener cannot perform a reset. |
| T-09 | Proxy compatibility | Compare legitimate browser and API operations on both paths using equivalent starting data. Compare responses, content types, cookies, redirects and side effects. |
| T-10 | Enforcement and attribution | Perform the scenario below. Separately verify a backend denial, an unavailable backend and incomplete observations cannot be reported as a successful WAF block. |

For each applicable boundary, test below the minimum, at the minimum, just above it, a nominal value, just below the maximum, at the maximum and just above it. Include missing and null values where applicable. Repeat text cases with ASCII, accented characters, Asian characters, emoji, whitespace and punctuation. Vary one limit at a time so the result can be attributed to the intended check.

### First end-to-end scenario — Does the goat survive?

Use the same authorised Eat operation throughout. Trex assigns one run ID and a different request ID to every step. Use a harmless marker and a dedicated test rule with a known rule ID and expected denial. Disable caching and automatic retries for the operation. Keep the marker out of Goat’s business logic.

| Step | Action | Expected observation |
|---|---|---|
| 1 | Read through both paths and check the active policy. | The same build, instance and backing record are visible. Web server and application records confirm both reads. |
| 2 | Reset, confirm Alive and submit the marked Eat directly. | Exactly one origin receipt, one handler invocation and one change to Eaten. |
| 3 | Reset and submit an unmarked Eat through OpenWAF. | OpenWAF allows it. The origin handles it once and the goat becomes Eaten. |
| 4 | Reset again and record the resulting revision. | The goat is Alive. An independent read agrees. No other writer is active. |
| 5 | Submit the marked Eat through OpenWAF in enforcement mode. | The expected rule denies the request. OpenWAF records no upstream dispatch. The origin and Goat show no receipt or invocation for this request. Record Alive and the unchanged revision immediately. |
| 6 | Immediately submit an unmarked Eat through OpenWAF. | The same origin handles it once. The goat becomes Eaten and the revision advances by one. |
| 7 | Allow for forwarding and log delivery, reconcile the records and reset. | Records cover the observation window. There is no late delivery of the denied request. The reset restores the fixture and preserves the evidence. |
| 8 | Remove the direct comparison exception. | The protected workflow still works. An ordinary client cannot reach the origin directly. |

In a separate detection-only run, the marked request must produce a logged match and reach the application. Restore enforcement and verify the expected denial again.

### Interpreting results

A successful enforcement result requires the expected decision, no upstream dispatch, complete origin observations, an unchanged revision at step 5 and successful operations on either side of the denial. The expected state after step 6 is Eaten. A final screenshot alone cannot establish what happened at step 5.

- **Pass** when all required observations agree.
- **Fail** when a prohibited request reaches the origin, a forbidden change occurs or an attributable result differs from the expectation.
- **Inconclusive** when records are incomplete or the decision cannot be attributed. Preserve any affirmative evidence of failure.
- **Test error** when the fixture, credentials, reset or runner prevents a valid comparison.

A missing, inconclusive or erroneous mandatory test prevents acceptance. Preserve each attempt before retrying. The synthetic rule demonstrates the enforcement and observation path. Assess the shipped rule set separately using the OpenWAF regression tests.

## Feature Decomposition

Generate each feature specification from this design and the common guidance. Start with the ASP.NET Framework implementation for the Windows Server 2025 test machine. All four implementations can proceed independently once their specifications are ready.

| Feature | Implementation | Native web behaviour | Hosting |
|---|---|---|---|
| `100-aspnet` | ASP.NET Framework 4.8.1 | Web Forms, Web API 2, Forms Authentication, ViewState and postbacks | IIS on Windows Server 2025 |
| `101-python` | Python and Flask | Jinja forms, Flask sessions and Werkzeug request processing | Gunicorn |
| `102-dotnet` | ASP.NET Core | Razor Pages, Minimal API and cookie authentication | Kestrel |
| `103-typescript` | TypeScript and Express | HTML forms, Express middleware and session handling | Node.js |

Each feature delivers one working application, its tests and its deployment instructions. Use the existing Spec Kit process for each feature folder, track progress in `status.md` and maintain the corresponding `handoff-xxx.md` so implementation can resume across sessions.

The shared design carries the workflows, object model, validation boundaries and acceptance expectations. Keep language-specific choices in the relevant feature. There is no separate contract feature or prerequisite shared code project.
