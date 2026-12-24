using System;

namespace CyberAus.Goat
{
    /// <summary>
    /// The initial fixture values for the single goat record. Both the store
    /// seed and the reset operation restore these exact values so comparison
    /// runs start from identical data.
    /// </summary>
    public static class GoatFixture
    {
        /// <summary>The fixture goat name.</summary>
        public const string Name = "Billy";

        /// <summary>The fixture multiline description.</summary>
        public const string Description =
            "The one and only goat.\r\nLives at CyberAus.";

        /// <summary>The fixture photograph bytes: a minimal valid 1x1 PNG.</summary>
        public static readonly byte[] Photograph = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==");
    }
}