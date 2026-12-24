using System;
using Xunit;

namespace CyberAus.Goat.Tests
{
    /// <summary>
    /// T-01 object model tests: six-field round trips, Alive state, Eat and
    /// repeat conflict, reset from both states and relative revision rules.
    /// </summary>
    public class GoatTests
    {
        private static Goat NewGoat()
        {
            return new Goat(
                Fixture.OriginalId,
                Fixture.OriginalName,
                Fixture.OriginalDescription,
                Fixture.OriginalPhoto);
        }

        [Fact]
        public void SixFieldRoundTrip_PreservesEveryProperty()
        {
            Goat goat = NewGoat();

            Assert.Equal(Fixture.OriginalId, goat.Id);
            Assert.Equal(Fixture.OriginalName, goat.Name);
            Assert.Equal(Fixture.OriginalDescription, goat.Description);
            Assert.Equal(Fixture.OriginalPhoto, goat.Photograph);
            Assert.True(goat.IsAlive);
            Assert.Equal(0, goat.Revision);
        }

        [Fact]
        public void Eat_FromAlive_ChangesStateAndIncrementsRevisionOnce()
        {
            Goat goat = NewGoat();

            goat.Eat();

            Assert.False(goat.IsAlive);
            Assert.Equal(1, goat.Revision);
        }

        [Fact]
        public void Eat_WhenAlreadyEaten_ConflictsAndLeavesStateUnchanged()
        {
            Goat goat = NewGoat();
            goat.Eat();

            Assert.Throws<GoatStateException>(() => goat.Eat());
            Assert.False(goat.IsAlive);
            Assert.Equal(1, goat.Revision);
        }

        [Fact]
        public void Reset_FromAlive_RestoresFixtureAndIncrementsRevision()
        {
            Goat goat = NewGoat();
            goat.ApplyEdit("Changed", "Changed description");

            goat.Reset(Fixture.OriginalName, Fixture.OriginalDescription, Fixture.OriginalPhoto);

            Assert.Equal(Fixture.OriginalName, goat.Name);
            Assert.Equal(Fixture.OriginalDescription, goat.Description);
            Assert.Equal(Fixture.OriginalPhoto, goat.Photograph);
            Assert.True(goat.IsAlive);
            // The edit advanced to 1; the reset advances again to 2 (never rewound).
            Assert.Equal(2, goat.Revision);
        }

        [Fact]
        public void Reset_FromEaten_RestoresFixtureAndIncrementsRevision()
        {
            Goat goat = NewGoat();
            goat.Eat();

            goat.Reset(Fixture.OriginalName, Fixture.OriginalDescription, Fixture.OriginalPhoto);

            Assert.True(goat.IsAlive);
            // Eat advanced to 1; the reset advances again to 2 (never rewound).
            Assert.Equal(2, goat.Revision);
        }

        [Fact]
        public void Revision_NeverRewinds_AcrossEatThenReset()
        {
            Goat goat = NewGoat();

            goat.Eat();
            goat.Reset(Fixture.OriginalName, Fixture.OriginalDescription, Fixture.OriginalPhoto);

            // Alive at 0 becomes Eaten at 1 and Alive again at 2: the final
            // Boolean alone would hide the earlier Eat.
            Assert.True(goat.IsAlive);
            Assert.Equal(2, goat.Revision);
        }

        [Fact]
        public void Edit_ChangesOnlySuppliedFieldsAndIncrementsRevisionOnce()
        {
            Goat goat = NewGoat();

            goat.ApplyEdit("Bleating Billy", "Second line\r\nwith unicode: é 羊 🐐");

            Assert.Equal("Bleating Billy", goat.Name);
            Assert.Equal("Second line\r\nwith unicode: é 羊 🐐", goat.Description);
            Assert.Equal(Fixture.OriginalPhoto, goat.Photograph);
            Assert.True(goat.IsAlive);
            Assert.Equal(1, goat.Revision);
        }

        [Fact]
        public void Upload_ReplacesPhotographAndIncrementsRevisionOnce()
        {
            Goat goat = NewGoat();

            goat.ApplyPhotoUpload(Fixture.AlternatePhoto);

            Assert.Equal(Fixture.AlternatePhoto, goat.Photograph);
            Assert.Equal(Fixture.OriginalName, goat.Name);
            Assert.True(goat.IsAlive);
            Assert.Equal(1, goat.Revision);
        }

        [Fact]
        public void Eat_PreservesTheStoredPhotograph()
        {
            Goat goat = NewGoat();

            goat.Eat();

            Assert.Equal(Fixture.OriginalPhoto, goat.Photograph);
        }
    }
}