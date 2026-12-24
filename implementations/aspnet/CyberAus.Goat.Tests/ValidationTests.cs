using System;
using System.Linq;
using Xunit;

namespace CyberAus.Goat.Tests
{
    /// <summary>
    /// T-06 field validation tests using the design field table: Unicode scalar
    /// counts, image size versus valid content, filename rules, empty
    /// description and missing name. Type and range restrictions are exercised
    /// one boundary at a time.
    /// </summary>
    public class ValidationTests
    {
        // --- Name: 1..64 printable Unicode scalars -------------------------

        [Fact]
        public void ValidateName_RejectsInvalidValues()
        {
            // Check each case individually so a single failure identifies the value.
            Assert.False(GoatValidator.IsValidName(""), "empty");
            Assert.False(GoatValidator.IsValidName("   "), "whitespace only");
            Assert.False(GoatValidator.IsValidName(new string('x', 65)), "over max length");
            Assert.False(GoatValidator.IsValidName("bad\nname"), "embedded newline");
        }

        [Fact]
        public void ValidateName_AcceptsValidValues()
        {
            // Check each case individually so a single failure identifies the value.
            Assert.True(GoatValidator.IsValidName("a"), "single letter");
            Assert.True(GoatValidator.IsValidName(new string('x', 64)), "max length");
            Assert.True(GoatValidator.IsValidName("Billy"), "fixture name");
            Assert.True(GoatValidator.IsValidName("Bleating Billy"), "internal space");
            Assert.True(GoatValidator.IsValidName("Édouard"), "accented letters");
            Assert.True(GoatValidator.IsValidName("山羊"), "CJK characters");
            Assert.True(GoatValidator.IsValidName("🐐"), "emoji surrogate pair");
            Assert.True(GoatValidator.IsValidName("punct! @#%^&*()"), "punctuation");
        }

        // --- Description: 0..4096 multiline Unicode ------------------------

        [Fact]
        public void ValidateDescription_EmptyIsValid()
        {
            Assert.True(GoatValidator.IsValidDescription(""));
        }

        [Fact]
        public void ValidateDescription_RejectsInvalidValues()
        {
            Assert.False(GoatValidator.IsValidDescription(new string('x', 4097)));
            Assert.False(GoatValidator.IsValidDescription(null));
        }

        [Fact]
        public void ValidateDescription_AcceptsMaximumAndMultiline()
        {
            Assert.True(GoatValidator.IsValidDescription(new string('x', 4096)));
            Assert.True(GoatValidator.IsValidDescription("line one\r\nline two\nline three"));
        }

        // --- Username: 1..64 alnum/underscore/hyphen -----------------------

        [Fact]
        public void ValidateUsername_RejectsInvalidValues()
        {
            Assert.False(GoatValidator.IsValidUsername(""));
            Assert.False(GoatValidator.IsValidUsername("has space"));
            Assert.False(GoatValidator.IsValidUsername("has.dot"));
            Assert.False(GoatValidator.IsValidUsername(new string('u', 65)));
        }

        [Fact]
        public void ValidateUsername_AcceptsValidValues()
        {
            Assert.True(GoatValidator.IsValidUsername("trex"));
            Assert.True(GoatValidator.IsValidUsername("test_user"));
            Assert.True(GoatValidator.IsValidUsername("test-user"));
            Assert.True(GoatValidator.IsValidUsername(new string('u', 64)));
        }

        // --- Password: 1..128 Unicode including whitespace -----------------

        [Fact]
        public void ValidatePassword_RejectsInvalidValues()
        {
            Assert.False(GoatValidator.IsValidPassword(""));
            Assert.False(GoatValidator.IsValidPassword(new string('p', 129)));
        }

        [Fact]
        public void ValidatePassword_AcceptsValidValues()
        {
            Assert.True(GoatValidator.IsValidPassword("x"));
            Assert.True(GoatValidator.IsValidPassword(" leading and trailing "));
            Assert.True(GoatValidator.IsValidPassword(new string('p', 128)));
        }

        // --- Search value: 0..128 printable Unicode ------------------------

        [Fact]
        public void ValidateSearch_RejectsInvalidValues()
        {
            Assert.False(GoatValidator.IsValidSearch(new string('s', 129)));
            Assert.False(GoatValidator.IsValidSearch("bad\nsearch"));
        }

        [Fact]
        public void ValidateSearch_AcceptsEmptyAndMaximum()
        {
            Assert.True(GoatValidator.IsValidSearch(""));
            Assert.True(GoatValidator.IsValidSearch(new string('s', 128)));
        }

        // --- Photograph: 1 byte .. 2 MiB, JPEG or PNG valid content --------

        [Fact]
        public void ValidatePhotograph_RejectsEmptyAndOversized()
        {
            Assert.False(GoatValidator.IsValidPhotograph(new byte[0], "photo.png"));
            Assert.False(GoatValidator.IsValidPhotograph(new byte[2 * 1024 * 1024 + 1], "photo.png"));
        }

        [Fact]
        public void ValidatePhotograph_RejectsValidSizeWithInvalidContent()
        {
            // Right size, wrong content: not a JPEG or PNG.
            byte[] notAnImage = new byte[1024];
            Assert.False(GoatValidator.IsValidPhotograph(notAnImage, "photo.png"));
        }

        [Fact]
        public void ValidatePhotograph_AcceptsValidPngAndJpeg()
        {
            Assert.True(GoatValidator.IsValidPhotograph(Fixture.OriginalPhoto, "photo.png"));
            Assert.True(GoatValidator.IsValidPhotograph(Fixture.AlternatePhoto, "photo.jpg"));
        }

        // --- Filename: 1..255, filename only -------------------------------

        [Fact]
        public void ValidateFilename_RejectsInvalidValues()
        {
            Assert.False(GoatValidator.IsValidFilename(""));
            Assert.False(GoatValidator.IsValidFilename(new string('f', 256)));
            Assert.False(GoatValidator.IsValidFilename(@"path\to\photo.png"));
            Assert.False(GoatValidator.IsValidFilename("../photo.png"));
            Assert.False(GoatValidator.IsValidFilename("/etc/passwd"));
        }

        [Fact]
        public void ValidateFilename_AcceptsValidValues()
        {
            Assert.True(GoatValidator.IsValidFilename("a"));
            Assert.True(GoatValidator.IsValidFilename("photo.png"));
            Assert.True(GoatValidator.IsValidFilename(new string('f', 255)));
        }

        // --- ID and Revision ranges ----------------------------------------

        [Fact]
        public void ValidateId_RejectsOutOfRange()
        {
            Assert.False(GoatValidator.IsValidId(0));
            Assert.False(GoatValidator.IsValidId(-1));
            Assert.False(GoatValidator.IsValidId(2147483648L));
        }

        [Fact]
        public void ValidateId_AcceptsInRange()
        {
            Assert.True(GoatValidator.IsValidId(1));
            Assert.True(GoatValidator.IsValidId(2147483647));
        }

        [Fact]
        public void ValidateRevision_RejectsOutOfRange()
        {
            Assert.False(GoatValidator.IsValidRevision(-1));
            Assert.False(GoatValidator.IsValidRevision(2147483648L));
        }

        [Fact]
        public void ValidateRevision_AcceptsInRange()
        {
            Assert.True(GoatValidator.IsValidRevision(0));
            Assert.True(GoatValidator.IsValidRevision(2147483647));
        }

        // --- Unicode scalar counting ---------------------------------------

        [Fact]
        public void TextLength_CountsUnicodeScalarsNotBytes()
        {
            // "é" is one scalar in two UTF-16 code units; a surrogate pair is
            // two code units but one scalar. Lengths must be scalar counts.
            Assert.Equal(2, GoatValidator.ScalarLength("éa"));
            Assert.Equal(1, GoatValidator.ScalarLength("🐐"));
        }

        // --- Rejected changes leave the original object intact -------------

        [Fact]
        public void ApplyEdit_WithInvalidName_LeavesRecordUnchanged()
        {
            Goat goat = new Goat(Fixture.OriginalId, Fixture.OriginalName,
                Fixture.OriginalDescription, Fixture.OriginalPhoto);

            Assert.Throws<GoatValidationException>(() =>
                goat.ApplyEdit("", Fixture.OriginalDescription));

            Assert.Equal(Fixture.OriginalName, goat.Name);
            Assert.Equal(Fixture.OriginalDescription, goat.Description);
            Assert.Equal(0, goat.Revision);
        }

        [Fact]
        public void ApplyPhotoUpload_WithInvalidContent_LeavesRecordUnchanged()
        {
            Goat goat = new Goat(Fixture.OriginalId, Fixture.OriginalName,
                Fixture.OriginalDescription, Fixture.OriginalPhoto);

            Assert.Throws<GoatValidationException>(() =>
                goat.ApplyPhotoUpload(new byte[1024]));

            Assert.Equal(Fixture.OriginalPhoto, goat.Photograph);
            Assert.Equal(0, goat.Revision);
        }
    }
}