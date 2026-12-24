#!/usr/bin/env bash
# Build and run the Goat test suite under mono on Linux (feature 100-aspnet).
# On Windows, run CyberAus.Goat.Tests.dll with xunit.console.exe or the VS
# test adapter instead. `dotnet test` is intentionally not used for net481.
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
tests="$here/CyberAus.Goat.Tests"
out="$tests/bin/Debug/net481"
runner="$HOME/.nuget/packages/xunit.runner.console/2.9.2/tools/net481/xunit.console.exe"

dotnet build "$tests/CyberAus.Goat.Tests.csproj" -c Debug
cp "$runner" "$out/"
cd "$out"
exec mono xunit.console.exe CyberAus.Goat.Tests.dll "$@"