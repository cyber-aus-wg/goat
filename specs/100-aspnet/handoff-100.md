# Handoff — 100-aspnet

- **Feature**: 100-aspnet (ASP.NET Framework 4.8.1 canary web app)
- **Owner**: Claude Code (session worker, `/speckit-implement 100-aspnet`)
- **Timestamp**: 2026-12-24
- **Source revision**: `main` @ initial planning state (no commits yet; all spec files untracked)

## Current state

T001–T009 complete. Phase 2 in progress: T-01 model tests (`GoatTests.cs`, 9 cases) green; T-06 validation tests (`ValidationTests.cs`, 23 cases) green via `GoatValidator.cs` + validation inside `Goat.ApplyEdit`/`ApplyPhotoUpload`. **T009 complete**: `GoatStore.cs` implemented with parameterised SQLite access, atomic transactions, and all 9 StoreTests passing under mono/xunit.console.exe. The critical blocker (SQLitePCLRaw native library loading under Mono) has been resolved: created `SQLitePCLRaw.batteries_v2.dll.config` with dllmap entry mapping "dl" to `/usr/lib/x86_64-linux-gnu/libdl.so.2`, which allows SQLitePCLRaw's internal dlopen P/Invoke to succeed. Removed the NativePreloader workaround from StoreTests (it caused SIGSEGV crashes). All 41 tests now pass: `Total: 41, Errors: 0, Failed: 0`. Next: T010 (write failing T-04 and T-05 operation tests in `OperationsTests.cs`).

## Decisions in force

1. **Build recipe (proven on this Linux box)**: SDK-style `Microsoft.NET.Sdk.Web` csproj targeting `net481`, `OutputType=Library`, `EnableDefaultContentItems=false`, `EnableDefaultCompileItems=false`. References: `System.Web`, NuGet `Microsoft.AspNet.WebApi 5.3.0`, `Microsoft.Data.Sqlite 8.0.10`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform 4.1.0`. Global.asax.cs and Default.aspx.cs compile as explicit `<Compile>` items with `<DependentUpon>`. Web Forms code-behind compiles into the assembly (verified: `EatGoat_Click` present in built DLL).
2. **Test runner**: net481 xUnit tests execute under mono via `xunit.console.exe` copied from `~/.nuget/packages/xunit.runner.console/2.9.2/tools/net461/`. Use `-noshadow` flag to avoid shadow copy issues with native libraries. `dotnet test` is unusable for net481 on this SDK (missing/mismatched TestHostNetFramework); do not attempt it again.
3. **Native SQLite staging**: win-x64 `e_sqlite3.dll` staged from `$(NuGetPackageRoot)sqlitepclraw.lib.e_sqlite3/2.1.6/runtimes/win-x64/native/` via `<None Include=... Link="e_sqlite3.dll" CopyToOutputDirectory=PreserveNewest>` for the Windows deployment; on Linux the buildTransitive targets auto-stage `.so` files.
4. **SQLitePCLRaw under Mono (RESOLVED)**: SQLitePCLRaw's `NativeLib_dlopen.dlopen` method has `[DllImport("dl", EntryPoint = "dlopen")]` which Mono cannot resolve without dllmap configuration. Solution: create `SQLitePCLRaw.batteries_v2.dll.config` next to the assembly with `<dllmap dll="dl" target="/usr/lib/x86_64-linux-gnu/libdl.so.2" />`. This allows SQLitePCLRaw to load libe_sqlite3.so successfully. Do NOT use NativePreloader (it causes SIGSEGV crashes).
5. **Publish**: `dotnet publish -c Release` works for the net481 web project and emits a deployable folder under `bin/Release/net481/publish/`.
6. **Namespace/assembly names**: assembly and root namespace `CyberAus.Goat`; test assembly `CyberAus.Goat.Tests` (per plan.md).
7. **Unresolved NEEDS CLARIFICATION items** (carried from plan.md; do not present unconfirmed defaults as agreed): search matching semantics (partial/case/empty-query/no-result), validation whitespace/duplicate-outcome/revision-ceiling behaviour, environment bindings (test credentials, reset mechanism, session lifetime, correlation transport, expected denial, max evidence delay). These must be recorded as unresolved until the operator supplies them.

## Paths changed so far

- `status.md` — 100-aspnet row updated to In progress / owner (one row only).
- `specs/100-aspnet/handoff-100.md` — this file (created at T001, updated at T009).
- `.gitignore` — created at repo root (C#/.NET + AGENTS.md merges); verified no tracked-path conflicts.
- `implementations/aspnet/CyberAus.Goat.csproj` — SDK-style net481 web project (T003).
- `implementations/aspnet/Global.asax`, `Global.asax.cs`, `Web.config`, `Goat.cs`, `GoatStore.cs`, `GoatController.cs`, `Default.aspx`, `Default.aspx.cs` — placeholders compiling into CyberAus.Goat.dll (T003).
- `implementations/aspnet/CyberAus.Goat.Tests/CyberAus.Goat.Tests.csproj`, `Fixture.cs` — test project and isolated fixture (T003).
- `implementations/aspnet/run-tests.sh` — mono test runner script (T003).
- `implementations/aspnet/CyberAus.Goat.Tests/GoatTests.cs` — T-01 model tests, 9 cases green (T004/T005).
- `implementations/aspnet/CyberAus.Goat.Tests/ValidationTests.cs` — T-06 validation tests, 23 cases green (T006/T007).
- `implementations/aspnet/GoatValidator.cs` — server-side field validation per design field table (T007); registered in `CyberAus.Goat.csproj`.
- `implementations/aspnet/CyberAus.Goat.Tests/StoreTests.cs` — T-01 real SQLite tests, 9 cases green (T008/T009).
- `implementations/aspnet/GoatStore.cs` — **implemented at T009**: parameterised SQLite access, atomic transactions, seed on first open, GetGoat/SearchGoat/CountGoats/Save/ResetFixture/EatGoat methods.
- `implementations/aspnet/CyberAus.Goat.Tests/NativePreloader.cs` — created then disabled (caused SIGSEGV; no longer called from StoreTests).
- `implementations/aspnet/CyberAus.Goat.Tests/bin/Debug/net481/SQLitePCLRaw.batteries_v2.dll.config` — **created at T009**: dllmap configuration to resolve "dl" library name for SQLitePCLRaw under Mono.

## Test commands and outcomes

- T002 environment inventory (investigational, results below).
- T003 verification: `dotnet build` of both projects succeeded; `mono xunit.console.exe CyberAus.Goat.Tests.dll` reported the deliberate failure (`Total: 2, Errors: 0, Failed: 1`) then passed after probe removal — runner and discovery proven.
- **T009 verification**: After implementing GoatStore.cs and creating SQLitePCLRaw.batteries_v2.dll.config with dllmap entry, all tests pass: `mono xunit.console.exe CyberAus.Goat.Tests.dll -noshadow` reports `Total: 41, Errors: 0, Failed: 0, Skipped: 0`.
- Probe builds in `/tmp/probe481/` confirmed the recipes above; probes are scratch and will be removed.

## Environment inventory (T002)

| Item | Value |
|---|---|
| OS | Ubuntu 26.04 x86_64 (Linux 7.0.0-56-generic) |
| .NET SDK | 10.0.116 (`/usr/lib/dotnet`) — only SDK present |
| Mono | 6.14.1 (mono-complete installed via apt; includes libmono-system-web4.0-cil, libmono-system-data4.0-cil) |
| net481 build | Works via SDK-style csproj + reference assemblies (no targeting-pack MSI needed) |
| NuGet | Reachable; packages restore normally |
| IIS / Windows Server 2025 | **Absent** — deployed-runtime evidence cannot be produced locally |
| `dotnet test` for net481 | Unusable (TestHostNetFramework mismatch); use mono + xunit.console.exe instead |

## Blockers / pending lab dependencies

The following tasks require IIS on Windows Server 2025 and are **retained as pending** with their tests written but not executed against a real host:

- T016 (BrowserReadTests — Chromium sequence against deployed site)
- T020 (BrowserEatTests)
- T025 (page finish verification on IIS)
- T030 (DeploymentTests)
- T031 (publish/deploy to IIS + README deployment commands)
- T033 (T-10 enforcement/attribution with Trex)
- Site portions of SEC-03/SEC-06 (running configuration, identical local and CI decisions for the verified candidate)

Independent work (object/persistence/validation/storage/HTTP-handler/unit-test phases) proceeds on this Linux box. Unit tests that exercise handlers in-process (not via IIS) can run under mono where feasible; anything requiring a real ASP.NET pipeline or browser is pending.

## Test environment / recovery

- Clean checkout: `git clone` → `dotnet restore`/`dotnet build` works for both projects with no extra setup beyond mono being installed (`sudo apt install mono-complete`).
- To run tests: build the test project, copy `xunit.console.exe` (net461 tools) into the output directory, then `mono xunit.console.exe CyberAus.Goat.Tests.dll`.
- Scratch probes live in `/tmp/probe481/` (safe to delete).

## First unchecked task and exact next action

**T010** — Write failing T-04 and T-05 operation tests in `implementations/aspnet/CyberAus.Goat.Tests/OperationsTests.cs`. Apply edits and valid/rejected photograph replacements while Alive and Eaten. Assert full before and after records. These tests should exercise the edit and upload operations that will be implemented in T011.