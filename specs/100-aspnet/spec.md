# 100-aspnet · Goat for ASP.NET Framework 4.8.1

**Planning specification · 24 December 2026 · CyberAus · MIT**

[Design](../../design/Goat-design.md) · [Local principles](constitution-part.md) · [Plan](plan.md) · [Tasks](tasks.md) · [Review](checklist.md)

## Outcome

An operator needs to tell whether a normal transaction survived the proxy and whether a denied transaction reached a healthy origin. Deliver an independent ASP.NET Framework 4.8.1 application on IIS on Windows Server 2025. Web Forms server controls must submit genuine postbacks with ViewState and event validation enabled. A browser API call cannot stand in for this test.

Keep the native page and the API on the same record. Trex supplies requests and collects evidence. The verifier attributes decisions. Exclude an administration page, extra users, dedicated health or diagnostics routes, a shared code project and any embedded test policy.

## User stories and acceptance scenarios

P1 identifies the core canary and evidence. P2 covers the additional input formats. Tasks sequence the integrated P1 trial after both sets of workflows. All stories are required for acceptance. Start each independent test with a fresh fixture and the appropriate session.

### US1 · Sign in and inspect the goat · P1

An operator needs a working read before interpreting a failed write. Exercise with an isolated client and the original photograph.

| Given | When | Then |
|---|---|---|
| No session | Submit invalid credentials or fetch protected data | The API returns 401, protected content is absent and the record stays intact. |
| Valid credentials | Log in, retrieve the goat and download the photograph | The session works, the initial goat is Alive and the binary response matches the fixture. |
| An authenticated user | Search for the stored name and a distinct absent name | The first finds the goat, the second yields no result and neither changes the revision. |
| A saved session | Log out or let the session expire, then replay it | The old session fails. The browser returns to sign-in after logout. |

### US2 · Change state and restore the fixture · P1

Trex needs an observable change and a way to repeat it. Start at an independently read revision R.

1. Given Alive, when the authorised user selects Eat, then the state becomes Eaten at R+1, the eaten illustration appears on refresh and the stored photograph remains available.
2. Given Eaten, when the user repeats Eat, then return 409 and preserve R+1.
3. Given either state, when an ordinary session attempts reset, then it gains no reset authority. The public path must never perform the operation.
4. Given a private authorised reset, when Trex reads back the result, then the original values and Alive state are restored at the previous revision plus one. Prior evidence remains.

### US3 · Edit text and replace the photograph · P2

A user needs normal business inputs to work unchanged through the gateway. Independently test each write by reading through the other interface.

1. Given a valid name and multiline description, when saved by native form or JSON, then fetch the exact stored text and one increment. Display it encoded for the page.
2. Given an invalid field or unexpected writable property, when submitted, then reject the operation without persisting any part of the change.
3. Given one valid JPEG or PNG, when uploaded, then the downloaded bytes agree and the revision advances once. A failed replacement preserves the old image and revision.
4. Given an Eaten goat, a successful edit or upload retains the Eaten state.

### US4 · Prove what reached the origin · P1

A verifier needs independent observations. Use the isolated fixture and the [acceptance procedure](../acceptance.md#does-the-goat-survive).

1. Given one healthy build and database, when comparing authorised direct and protected operations, then business results and revision deltas agree after equivalent resets.
2. Given an enforcing test rule, when the marked Eat is denied, then observe its specific rule decision, no dispatch, no server receipt or invocation and no state change between two successful controls.
3. Given detection-only mode, when the marked operation matches, then the request reaches the handler once. Restore enforcement and recheck.
4. Given an application 403, offline origin or missing observation, the verifier cannot declare a successful WAF block. A positive prohibited receipt is a failure.

## Functional requirements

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

## Interface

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

Use a single signed-out view with username, password and Login. The signed-in view provides Search, image, state, name, description, file selection, Upload, Save, Eat and Logout. Keep native controls and consistent test selectors. A refreshed page must reflect a fresh read. Use the regular authenticated GET to establish availability.

## Persistent entity

| Property | Type | Purpose | Written by |
|---|---|---|---|
| `Id` | Integer | Identify the one stored goat across reads and resets. | Initial fixture |
| `Name` | String | Provide a searchable, editable short text value. | Initial fixture, edit and reset |
| `Description` | String | Exercise multiline free text, validation, persistence and output encoding. | Initial fixture, edit and reset |
| `Photograph` | Binary | Exercise multipart upload, binary storage and image retrieval. | Initial fixture, upload and reset |
| `IsAlive` | Boolean | Distinguish Alive from Eaten and select the displayed image. | Initial fixture, Eat and reset |
| `Revision` | Integer | Reveal committed changes even when the visible state later returns to its original value. | Each successful edit, upload, Eat and reset |

Seed a live goat once. The database has one table and one row. Credentials, session and request evidence are outside the Goat entity. Only name and description are JSON-editable. Treat revision as a stored counter. Reads, rejected operations and repeat Eat change nothing.

## Input boundaries and failures

Use the following design proposals as comparison fixtures. Document effective limits and which component enforced them. A lower upstream limit cannot demonstrate that the application validated the input.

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

Count text in Unicode scalar values. Measure transport sizes in bytes. Both edit fields are required and the description may be empty. Apply content checks independently of file length. Capture malformed syntax, missing, null, empty, whitespace-only, duplicate, mistyped and unexpected values in boundary tests.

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

Measure complete Web Forms posts including generated hidden fields. Compare effective IIS request filtering, System.Web body limits and application limits using the correct units. Keep framework fields separate from editable business fields. Preserve validation and ViewState protections. Distinguish native responses before the application from API validation results. A 500 is an error to investigate.

## Assumptions and evidence

The operator supplies a test identity, separate private reset authority, initial test data and equivalent access to both paths in comparison mode. Use synthetic data. Serialise state-changing runs per store. Restrict direct access again after comparison.

Collect build, instance, run and request IDs, UTC timing, route, method, status, authentication result, invocation count, errors and revisions before and after a write. Exclude credentials and session material. Use Global.asax with Global.asax.cs. Register Web API 2 routes and allocate the instance ID on Application_Start. Establish correlation on Application_BeginRequest, record duration and status on Application_EndRequest and sanitise Application_Error. Obtain separate IIS receipts even for requests that never enter System.Web.

## Success criteria

| ID | Required observation | Evidence |
|---|---|---|
| SC-01 | Sign-in, search, retrieval and logout work. No unauthorised or expired session succeeds. | T-02, T-03 |
| SC-02 | One increment per successful mutation and zero for rejected operations. Restart preserves the record. Only private reset succeeds. | T-01, T-08 |
| SC-03 | Text and photographs round-trip. Invalid cases preserve the record and the rejecting layer is known. | T-04, T-05, T-06 |
| SC-04 | All seven user workflows run on the native page and the API. Both routes to the same origin preserve legitimate outcomes. | T-07, T-09 |
| SC-05 | The eight-step trial and separate detection-only trial give the expected decisions. No negative control produces a false pass. | T-10 |
| SC-06 | The candidate can be deployed independently, with documented invocation, rollback, current tests, scans and a reproducible release decision. | SEC-01 through SEC-06 and [commissioning](../acceptance.md#operator-checklist) |
