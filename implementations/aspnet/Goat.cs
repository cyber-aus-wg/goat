using System;

namespace CyberAus.Goat
{
    /// <summary>
    /// Raised when an operation conflicts with the current goat state, such as
    /// eating an already eaten goat. Callers map this to HTTP 409.
    /// </summary>
    public class GoatStateException : Exception
    {
        /// <summary>Creates a state conflict exception with the given message.</summary>
        public GoatStateException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// The single Goat business record: identity, editable text, photograph,
    /// life state and revision counter. All state transitions live here so the
    /// page and the API cannot apply different rules.
    ///
    /// Invariants (design "State and revision rules"):
    /// - Reads change nothing; only successful edit, upload, Eat and reset move
    ///   the revision forward by exactly one.
    /// - A rejected operation leaves every property unchanged.
    /// - The revision never rewinds: a reset from Eaten at R returns the fixture
    ///   at R+1 with Alive state, so an earlier Eat stays visible in history.
    /// - Repeat Eat on an Eaten goat is a conflict and changes nothing.
    /// </summary>
    public class Goat
    {
        /// <summary>Identifies the one stored goat across reads and resets.</summary>
        public int Id { get; private set; }

        /// <summary>Searchable, editable short text value.</summary>
        public string Name { get; private set; }

        /// <summary>Multiline free text exercised by edit, validation and encoding.</summary>
        public string Description { get; private set; }

        /// <summary>The stored photograph bytes, kept with the other properties.</summary>
        public byte[] Photograph { get; private set; }

        /// <summary>Distinguishes Alive from Eaten and selects the displayed image.</summary>
        public bool IsAlive { get; private set; }

        /// <summary>Stored counter advanced by every successful write; never rewound.</summary>
        public int Revision { get; private set; }

        /// <summary>Creates a goat record in the initial fixture state (alive, revision 0).</summary>
        public Goat(int id, string name, string description, byte[] photograph)
        {
            Id = id;
            Name = name;
            Description = description;
            Photograph = photograph;
            IsAlive = true;
            Revision = 0;
        }

        /// <summary>
        /// Applies the Alive to Eaten transition. An already eaten goat raises a
        /// state conflict and leaves the record unchanged.
        /// </summary>
        public void Eat()
        {
            if (!IsAlive)
            {
                throw new GoatStateException("The goat has already been eaten.");
            }

            IsAlive = false;
            Revision++;
        }

        /// <summary>
        /// Restores the original fixture values and Alive state. The revision
        /// advances by one and is never rewound, so prior changes stay visible.
        /// </summary>
        public void Reset(string name, string description, byte[] photograph)
        {
            Name = name;
            Description = description;
            Photograph = photograph;
            IsAlive = true;
            Revision++;
        }

        /// <summary>
        /// Applies an accepted edit. Only name and description change; the
        /// photograph, life state and identity are untouched. The revision
        /// advances by one. Invalid input raises a validation exception before
        /// any property changes, so a rejected edit leaves the record intact.
        /// </summary>
        public void ApplyEdit(string name, string description)
        {
            if (!GoatValidator.IsValidName(name))
            {
                throw new GoatValidationException("The goat name is invalid.");
            }

            if (!GoatValidator.IsValidDescription(description))
            {
                throw new GoatValidationException("The goat description is invalid.");
            }

            Name = name;
            Description = description;
            Revision++;
        }

        /// <summary>
        /// Applies an accepted photograph replacement. The previous bytes are
        /// replaced only here; a rejected upload never reaches this method. The
        /// revision advances by one. Invalid content raises a validation
        /// exception before any property changes, so the record stays intact.
        /// </summary>
        public void ApplyPhotoUpload(byte[] photograph)
        {
            if (!GoatValidator.IsValidPhotograph(photograph, "photo"))
            {
                throw new GoatValidationException("The goat photograph is invalid.");
            }

            Photograph = photograph;
            Revision++;
        }
    }
}