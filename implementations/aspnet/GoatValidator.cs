using System;

namespace CyberAus.Goat
{
    /// <summary>
    /// Raised when a supplied value fails the design field table. Callers map
    /// this to HTTP 400 (or 422 where the boundary distinguishes semantics).
    /// </summary>
    public class GoatValidationException : Exception
    {
        /// <summary>Creates a validation exception with the given message.</summary>
        public GoatValidationException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Server-side field validation for the design "Fields" table. Text lengths
    /// are counted in Unicode scalar values; transport sizes are measured in
    /// bytes. These rules apply to every entry point (page, API and store) so
    /// all transports enforce identical boundaries. Transport-specific checks
    /// (media types, multipart framing, body limits) stay at the boundary.
    /// </summary>
    public static class GoatValidator
    {
        private const int NameMaxLength = 64;
        private const int DescriptionMaxLength = 4096;
        private const int UsernameMaxLength = 64;
        private const int PasswordMaxLength = 128;
        private const int SearchMaxLength = 128;
        private const int FilenameMaxLength = 255;
        private const long PhotographMaxBytes = 2L * 1024 * 1024;
        private const int IdMaxValue = 2147483647;

        /// <summary>
        /// Counts Unicode scalar values in the text. A surrogate pair counts as
        /// one scalar, matching the design rule for measuring text lengths.
        /// </summary>
        public static int ScalarLength(string value)
        {
            if (value == null)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < value.Length; i++)
            {
                count++;
                if (char.IsHighSurrogate(value[i]) && i + 1 < value.Length && char.IsLowSurrogate(value[i + 1]))
                {
                    i++;
                }
            }

            return count;
        }

        /// <summary>Validates the goat name: 1..64 printable Unicode scalars.</summary>
        public static bool IsValidName(string name)
        {
            if (name == null)
            {
                return false;
            }

            int length = ScalarLength(name);
            if (length < 1 || length > NameMaxLength)
            {
                return false;
            }

            // A whitespace-only name carries no text content and is invalid.
            bool hasNonWhitespace = false;
            foreach (char c in name)
            {
                if (!char.IsWhiteSpace(c))
                {
                    hasNonWhitespace = true;
                    break;
                }
            }

            if (!hasNonWhitespace)
            {
                return false;
            }

            return IsPrintableUnicode(name);
        }

        /// <summary>Validates the goat description: 0..4096 multiline Unicode scalars.</summary>
        public static bool IsValidDescription(string description)
        {
            if (description == null)
            {
                return false;
            }

            int length = ScalarLength(description);
            if (length > DescriptionMaxLength)
            {
                return false;
            }

            // Newlines are part of the multiline contract, so they are allowed.
            foreach (char c in description)
            {
                if (!IsPrintableUnicode(c) && c != '\r' && c != '\n')
                {
                    return false;
                }
            }

            // Whitespace-only descriptions carry no text content and are invalid.
            bool hasNonWhitespace = false;
            foreach (char c in description)
            {
                if (!char.IsWhiteSpace(c))
                {
                    hasNonWhitespace = true;
                    break;
                }
            }

            return hasNonWhitespace || description.Length == 0;
        }

        /// <summary>Validates a username: 1..64 alphanumeric, underscore or hyphen.</summary>
        public static bool IsValidUsername(string username)
        {
            if (username == null || username.Length < 1 || username.Length > UsernameMaxLength)
            {
                return false;
            }

            foreach (char c in username)
            {
                if (!IsAsciiLetterOrDigit(c) && c != '_' && c != '-')
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Validates a password: 1..128 Unicode scalars including whitespace.</summary>
        public static bool IsValidPassword(string password)
        {
            if (password == null)
            {
                return false;
            }

            int length = ScalarLength(password);
            return length >= 1 && length <= PasswordMaxLength;
        }

        /// <summary>Validates a search value: 0..128 printable Unicode scalars.</summary>
        public static bool IsValidSearch(string search)
        {
            if (search == null)
            {
                return false;
            }

            int length = ScalarLength(search);
            if (length > SearchMaxLength)
            {
                return false;
            }

            return IsPrintableUnicode(search);
        }

        /// <summary>Validates a photograph filename: 1..255 characters, filename only.</summary>
        public static bool IsValidFilename(string filename)
        {
            if (filename == null || filename.Length < 1 || filename.Length > FilenameMaxLength)
            {
                return false;
            }

            // Reject any path separator or traversal attempt: the value must be
            // a bare filename with no directory component.
            foreach (char c in filename)
            {
                if (c == '/' || c == '\\' || c == '\0')
                {
                    return false;
                }
            }

            if (filename == "." || filename == "..")
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validates photograph content: 1 byte .. 2 MiB, and the bytes must be
        /// a JPEG or PNG image. Size is measured in bytes; content is checked
        /// against the magic-number signatures.
        /// </summary>
        public static bool IsValidPhotograph(byte[] photograph, string filename)
        {
            if (photograph == null || photograph.Length < 1 || photograph.Length > PhotographMaxBytes)
            {
                return false;
            }

            if (!IsValidFilename(filename))
            {
                return false;
            }

            if (IsPng(photograph))
            {
                return true;
            }

            return IsJpeg(photograph);
        }

        /// <summary>Validates an identifier: 1..2,147,483,647.</summary>
        public static bool IsValidId(long id)
        {
            return id >= 1 && id <= IdMaxValue;
        }

        /// <summary>Validates a revision: 0..2,147,483,647.</summary>
        public static bool IsValidRevision(long revision)
        {
            return revision >= 0 && revision <= IdMaxValue;
        }

        private static bool IsPng(byte[] data)
        {
            // PNG signature: 89 50 4E 47 0D 0A 1A 0A.
            if (data.Length < 8)
            {
                return false;
            }

            byte[] pngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
            for (int i = 0; i < 8; i++)
            {
                if (data[i] != pngSignature[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsJpeg(byte[] data)
        {
            // JPEG SOI marker: FF D8.
            return data.Length >= 2 && data[0] == 0xFF && data[1] == 0xD8;
        }

        private static bool IsPrintableUnicode(string value)
        {
            foreach (char c in value)
            {
                if (!IsPrintableUnicode(c))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsPrintableUnicode(char c)
        {
            // "Printable Unicode" excludes control characters: C0 (0x00-0x1F),
            // DEL (0x7F) and C1 (0x80-0x9F). Whitespace inside the text (space,
            // tab) is printable; leading/trailing whitespace-only values are
            // rejected separately by IsValidName. All other scalars — including
            // non-ASCII letters, punctuation and emoji — are allowed.
            if ((c >= 0x00 && c <= 0x1F) || c == 0x7F || (c >= 0x80 && c <= 0x9F))
            {
                return false;
            }

            return true;
        }

        private static bool IsAsciiLetterOrDigit(char c)
        {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9');
        }
    }
}