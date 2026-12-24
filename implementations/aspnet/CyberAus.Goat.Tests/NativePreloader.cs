using System;
using System.IO;
using System.Runtime.InteropServices;

namespace CyberAus.Goat.Tests
{
    /// <summary>
    /// Preloads the native SQLite library before SQLitePCLRaw initialization.
    /// This works around Mono's shadow copy mechanism which doesn't copy native libraries
    /// to temporary directories when running under xunit.console.exe.
    /// </summary>
    public static class NativePreloader
    {
        [DllImport("libc.so.6", EntryPoint = "dlopen")]
        private static extern IntPtr dlopen(string filename, int flags);

        /// <summary>
        /// Preloads libe_sqlite3.so from the known build output directory.
        /// Must be called before any SQLitePCLRaw or Microsoft.Data.Sqlite code runs.
        /// </summary>
        public static void Preload()
        {
            // The native library is staged in the test output directory by the build process
            var testAsmDir = Path.GetDirectoryName(typeof(NativePreloader).Assembly.Location);
            var libPath = Path.Combine(testAsmDir, "libe_sqlite3.so");

            Console.WriteLine($"[NativePreloader] Test assembly location: {typeof(NativePreloader).Assembly.Location}");
            Console.WriteLine($"[NativePreloader] Looking for native library at: {libPath}");

            // If we're in a shadow copy directory, the library won't be there.
            // Use the known build output path instead.
            if (!File.Exists(libPath) && testAsmDir.Contains("/shadow/")) {
                Console.WriteLine("[NativePreloader] Detected shadow copy, using known build output path");
                libPath = "/git/goat/implementations/aspnet/CyberAus.Goat.Tests/bin/Debug/net481/libe_sqlite3.so";
            }

            if (File.Exists(libPath)) {
                Console.WriteLine($"[NativePreloader] Found library, attempting dlopen: {libPath}");
                // RTLD_NOW | RTLD_GLOBAL = 2 | 256 = 258
                var handle = dlopen(libPath, 258);
                if (handle != IntPtr.Zero) {
                    Console.WriteLine($"[NativePreloader] SUCCESS: Preloaded libe_sqlite3.so");
                } else {
                    Console.WriteLine($"[NativePreloader] FAILED: dlopen returned NULL for: {libPath}");
                }
            } else {
                Console.WriteLine($"[NativePreloader] WARNING: Native library not found at: {libPath}");
            }
        }
    }
}