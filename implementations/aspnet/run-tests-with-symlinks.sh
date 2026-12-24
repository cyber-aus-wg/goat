#!/bin/bash
# Test runner that creates symlinks in xunit's shadow copy directory
# This works around the issue where Mono doesn't copy native libraries to shadow directories

set -e

cd "$(dirname "$0")/CyberAus.Goat.Tests/bin/Debug/net481"

echo "=== Starting xunit with symlink workaround ==="

# Start xunit in background
mono xunit.console.exe CyberAus.Goat.Tests.dll -class CyberAus.Goat.Tests.StoreTests &
XUNIT_PID=$!

# Wait a moment for shadow directory to be created
sleep 0.5

# Find the shadow directory (it will be under /tmp/<guid>/<guid>/assembly/shadow/)
SHADOW_DIR=$(find /tmp -type d -path '*/assembly/shadow/*' 2>/dev/null | head -1)

if [ -n "$SHADOW_DIR" ]; then
    echo "Found shadow directory: $SHADOW_DIR"

    # Create symlinks to the native library
    REAL_LIB="$(pwd)/libe_sqlite3.so"

    ln -sf "$REAL_LIB" "$SHADOW_DIR/libe_sqlite3.so"
    echo "Created symlink: $SHADOW_DIR/libe_sqlite3.so"

    mkdir -p "$SHADOW_DIR/runtimes/linux-x64/native"
    ln -sf "$REAL_LIB" "$SHADOW_DIR/runtimes/linux-x64/native/libe_sqlite3.so"
    echo "Created symlink: $SHADOW_DIR/runtimes/linux-x64/native/libe_sqlite3.so"
else
    echo 'WARNING: Could not find shadow directory'
fi

# Wait for xunit to finish
wait $XUNIT_PID
EXIT_CODE=$?

echo ""
echo "=== Test run completed with exit code: $EXIT_CODE ==="

exit $EXIT_CODE
