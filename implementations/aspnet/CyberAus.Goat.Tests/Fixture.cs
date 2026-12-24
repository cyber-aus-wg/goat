using System;
using System.IO;

namespace CyberAus.Goat.Tests
{
    /// <summary>
    /// Isolated test fixture for the Goat acceptance cases. Provides known text
    /// values and original photograph bytes (a minimal valid PNG and JPEG) plus
    /// a fresh temporary SQLite database per test so state-changing runs stay
    /// serialised and reproducible from a clean checkout.
    /// </summary>
    public static class Fixture
    {
        /// <summary>The predefined test identity used across the acceptance cases.</summary>
        public const string TestUsername = "trex";

        /// <summary>The password for the predefined test identity (synthetic data).</summary>
        public const string TestPassword = "Canary!2026";

        /// <summary>The original goat name from the initial fixture.</summary>
        public const string OriginalName = "Billy";

        /// <summary>The original multiline description from the initial fixture.</summary>
        public const string OriginalDescription =
            "The one and only goat.\r\nLives at CyberAus.";

        /// <summary>The fixed identifier of the single stored goat.</summary>
        public const int OriginalId = 1;

        /// <summary>Original photograph bytes: a minimal valid 1x1 PNG.</summary>
        public static readonly byte[] OriginalPhoto = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==");

        /// <summary>Alternate photograph bytes: a minimal valid 1x1 JPEG.</summary>
        public static readonly byte[] AlternatePhoto = Convert.FromBase64String(
            "/9j/4AAQSkZJRgABAQEAYABgAAD/2wBDAAgGBgcGBQgHBwcJCQgKDBQNDAsLDBkSEw8UHRofHh0a" +
            "HBwgJC4nICIsIxwcKDcpLDAxNDQ0Hyc5PTgyPC4zNDL/wAALCAABAAEBAREA/8QAFAABAAAAAAAA" +
            "AAAAAAAAAAAACf/EABQQAQAAAAAAAAAAAAAAAAAAAAD/2gAIAQEAAD8AVN//2Q==");

        /// <summary>Creates a fresh empty temporary directory for one test run.</summary>
        public static string CreateTempDirectory()
        {
            string path = Path.Combine(Path.GetTempPath(), "goat-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            return path;
        }

        /// <summary>Creates a fresh SQLite database file path in a new temporary directory.</summary>
        public static string CreateFreshDatabasePath()
        {
            return Path.Combine(CreateTempDirectory(), "goat.db");
        }

        /// <summary>Removes a temporary fixture directory created by this class.</summary>
        public static void Cleanup(string directory)
        {
            try
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, true);
                }
            }
            catch (IOException)
            {
                // Best effort; temporary directories are harmless leftovers.
            }
        }
    }
}