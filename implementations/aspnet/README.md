# Goat ASP.NET Implementation

ASP.NET Framework 4.8.1 canary web application for feature 100-aspnet. This is the single-record goat tracking system that records what actually reached the application while OpenWAF makes policy decisions upstream.

## Architecture

- **Platform**: .NET Framework 4.8.1 (net481)
- **Web Framework**: ASP.NET Web Forms with Web API 2
- **Database**: SQLite via Microsoft.Data.Sqlite 8.0.10 and SQLitePCLRaw
- **Testing**: xUnit 2.9.2 under Mono on Linux, designed for IIS deployment on Windows Server 2025
- **Assembly**: CyberAus.Goat.dll (root namespace: CyberAus.Goat)

## Project Structure

```
implementations/aspnet/
├── CyberAus.Goat.csproj          # Main web application project
├── Global.asax / .cs              # Application lifecycle events
├── Web.config                     # ASP.NET configuration
├── Default.aspx / .cs             # Web Forms UI (placeholder)
├── Goat.cs                        # Domain model with validation
├── GoatValidator.cs               # Server-side field validation
├── GoatStore.cs                   # SQLite persistence layer
├── GoatFixture.cs                 # Initial seed data
├── GoatController.cs              # Web API controller (placeholder)
├── CyberAus.Goat.Tests/           # xUnit test project
│   ├── GoatTests.cs               # Model tests (9 cases)
│   ├── ValidationTests.cs         # Validation tests (23 cases)
│   ├── StoreTests.cs              # SQLite persistence tests (9 cases)
│   └── Fixture.cs                 # Test fixture data
├── run-tests.sh                   # Linux test runner script
└── README.md                      # This file
```

## Building

### Prerequisites

- .NET SDK 10.0 or later (tested with 10.0.116)
- Mono 6.14.1 or later (for running tests on Linux)
- NuGet package restore access

### Build Commands

```bash
# Restore dependencies
dotnet restore implementations/aspnet/CyberAus.Goat.csproj

# Build in Debug configuration
dotnet build implementations/aspnet/CyberAus.Goat.csproj -c Debug

# Build in Release configuration
dotnet build implementations/aspnet/CyberAus.Goat.csproj -c Release

# Publish for deployment (creates bin/Release/net481/publish/)
dotnet publish implementations/aspnet/CyberAus.Goat.csproj -c Release
```

## Running Tests

### On Linux (Mono)

The test project targets .NET Framework 4.8.1 and runs under Mono using xunit.console.exe:

```bash
# Build the test project
cd implementations/aspnet
dotnet build CyberAus.Goat.Tests/CyberAus.Goat.Tests.csproj -c Debug

# Run tests with Mono
cd CyberAus.Goat.Tests/bin/Debug/net481
mono xunit.console.exe CyberAus.Goat.Tests.dll -noshadow
```

**Important**: Use the `-noshadow` flag to avoid shadow copy issues with native SQLite libraries.

### Test Results

Current test status: **41 tests passing**
- Model tests (GoatTests): 9 cases ✓
- Validation tests (ValidationTests): 23 cases ✓
- Store tests (StoreTests): 9 cases ✓

## Critical Configuration: SQLitePCLRaw on Mono

SQLitePCLRaw requires a dllmap configuration file to resolve the "dl" library name under Mono. This is automatically created during build but must be present for tests to run:

**File**: `CyberAus.Goat.Tests/bin/Debug/net481/SQLitePCLRaw.batteries_v2.dll.config`

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <dllmap dll="dl" target="/usr/lib/x86_64-linux-gnu/libdl.so.2" />
</configuration>
```

Without this configuration, SQLitePCLRaw's internal dlopen P/Invoke fails with "System.DllNotFoundException: dl" and tests crash with SIGSEGV.

## Native Library Staging

### Windows Deployment (IIS)

The project stages the Windows native SQLite library from NuGet:

```xml
<None Include="$(NuGetPackageRoot)sqlitepclraw.lib.e_sqlite3/2.1.6/runtimes/win-x64/native/e_sqlite3.dll">
  <Link>e_sqlite3.dll</Link>
  <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
</None>
```

This ensures `e_sqlite3.dll` is included in the published output for IIS deployment.

### Linux Development

On Linux, the buildTransitive targets automatically stage the `.so` files:
- `libe_sqlite3.so` (Linux x86-64)

## Deployment to IIS

### Prerequisites on Windows Server 2025

1. **IIS Role Services**: Install ASP.NET 4.8 and Web Forms role services
2. **Application Pool**: Create a .NET CLR v4.0 Integrated pool
3. **Native SQLite**: Ensure `e_sqlite3.dll` is in the application root or PATH
4. **Write Permissions**: Grant the application pool identity write access to the App_Data directory

### Deployment Steps

1. Publish the application:
   ```bash
   dotnet publish CyberAus.Goat.csproj -c Release
   ```

2. Copy the contents of `bin/Release/net481/publish/` to the IIS site root

3. Configure IIS:
   - Application Pool: .NET CLR v4.0, Integrated Pipeline
   - Physical Path: deployment directory
   - Ensure App_Data folder exists and has write permissions

4. Update `Web.config` connection string if using a custom database path

### Post-Deployment Verification

- Verify the application starts without errors
- Check that SQLite database is created in App_Data
- Test basic CRUD operations through the API
- ConfirmForms Authentication is working (when implemented)

## Implementation Status

### Completed (T001-T009)

- ✅ Project setup and environment configuration
- ✅ Goat domain model with six properties and state transitions
- ✅ Server-side validation for all fields
- ✅ SQLite persistence layer with atomic transactions
- ✅ Comprehensive test coverage (41 tests passing)
- ✅ Mono/Linux development environment working

### In Progress

- 🔄 T010: Operations tests (edit and photograph upload)

### Pending Lab Dependencies

The following tasks require IIS on Windows Server 2025 and are retained as pending:
- T016: BrowserReadTests (Chromium sequence)
- T020: BrowserEatTests
- T025: Page finish verification on IIS
- T030: DeploymentTests
- T031: Publish/deploy to IIS
- T033: T-10 enforcement with Trex

## Key Technical Decisions

1. **Build Recipe**: SDK-style csproj targeting net481 with explicit compile items (no recursive globs)
2. **Test Runner**: Mono + xunit.console.exe (dotnet test is unusable for net481 on this SDK)
3. **Native SQLite**: Separate staging for Windows (e_sqlite3.dll) and Linux (libe_sqlite3.so)
4. **SQLitePCLRaw Fix**: dllmap configuration required for Mono compatibility
5. **Namespace/Assembly**: CyberAus.Goat (assembly and root namespace)

## Troubleshooting

### Tests Fail with "DllNotFoundException: dl"

**Cause**: SQLitePCLRaw.batteries_v2.dll.config is missing or incorrect

**Solution**: Ensure the dllmap configuration file exists in the test output directory:
```bash
cat CyberAus.Goat.Tests/bin/Debug/net481/SQLitePCLRaw.batteries_v2.dll.config
```

Should contain: `<dllmap dll="dl" target="/usr/lib/x86_64-linux-gnu/libdl.so.2" />`

### Tests Crash with SIGSEGV

**Cause**: NativePreloader workaround is being called (it's been disabled)

**Solution**: Verify StoreTests.cs does NOT call `NativePreloader.Preload()` in the static constructor

### dotnet test Fails

**Cause**: TestHostNetFramework mismatch for net481 on this SDK

**Solution**: Use Mono + xunit.console.exe instead (see Running Tests section)

## References

- [Design Document](../../design/Goat-design.md)
- [Specification](../../specs/100-aspnet/spec.md)
- [Plan](../../specs/100-aspnet/plan.md)
- [Tasks](../../specs/100-aspnet/tasks.md)
- [Handoff](../../specs/100-aspnet/handoff-100.md)

## License

MIT (CyberAus work)