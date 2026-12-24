using System;
using System.IO;
using Microsoft.Data.Sqlite;
using Xunit;

namespace CyberAus.Goat.Tests
{
    /// <summary>
    /// T-01 real SQLite tests: initial seed, one row, bound name search, binary
    /// round-trip, interrupted update rollback, fresh open and reset at a
    /// nonzero revision. Every test uses an isolated on-disk database so state
    /// stays serialised and reproducible from a clean checkout.
    /// </summary>
    public class StoreTests : IDisposable
    {
        private readonly string _databasePath;

        static StoreTests()
        {
            // SQLitePCLRaw now loads the native library successfully via its own
            // mechanism with the dllmap configuration in place. The NativePreloader
            // is no longer needed and causes SIGSEGV crashes, so we don't call it.
        }

        public StoreTests()
        {
            _databasePath = Fixture.CreateFreshDatabasePath();
        }

        public void Dispose()
        {
            Fixture.Cleanup(Path.GetDirectoryName(_databasePath));
        }

        private GoatStore CreateStore()
        {
            return new GoatStore(_databasePath);
        }

        [Fact]
        public void Open_CreatesSchemaAndSeedsOneAliveGoat()
        {
            using (GoatStore store = CreateStore())
            {
                Goat goat = store.GetGoat(Fixture.OriginalId);

                Assert.NotNull(goat);
                Assert.Equal(Fixture.OriginalId, goat.Id);
                Assert.Equal(Fixture.OriginalName, goat.Name);
                Assert.Equal(Fixture.OriginalDescription, goat.Description);
                Assert.Equal(Fixture.OriginalPhoto, goat.Photograph);
                Assert.True(goat.IsAlive);
                Assert.Equal(0, goat.Revision);
            }
        }

        [Fact]
        public void Open_SeedsExactlyOneRow()
        {
            using (GoatStore store = CreateStore())
            {
                int count = store.CountGoats();

                Assert.Equal(1, count);
            }
        }

        [Fact]
        public void Search_ByName_ReturnsTheStoredGoat()
        {
            using (GoatStore store = CreateStore())
            {
                Goat goat = store.SearchGoat(Fixture.OriginalName);

                Assert.NotNull(goat);
                Assert.Equal(Fixture.OriginalId, goat.Id);
                Assert.Equal(Fixture.OriginalName, goat.Name);
            }
        }

        [Fact]
        public void Search_ByName_IsBoundParameterAndFindsNoAbsentName()
        {
            using (GoatStore store = CreateStore())
            {
                // A value containing SQL metacharacters must be treated as data,
                // not interpreted: no match, no error, record unchanged.
                Goat absent = store.SearchGoat("' OR '1'='1");
                Assert.Null(absent);

                // The stored name is still retrievable after the hostile probe.
                Goat found = store.SearchGoat(Fixture.OriginalName);
                Assert.NotNull(found);
            }
        }

        [Fact]
        public void Save_RoundTripsAllSixFieldsIncludingBinaryPhotograph()
        {
            using (GoatStore store = CreateStore())
            {
                Goat goat = store.GetGoat(Fixture.OriginalId);
                goat.ApplyEdit("Bleating Billy", "Second line\r\nwith unicode: é 羊 🐐");
                goat.ApplyPhotoUpload(Fixture.AlternatePhoto);

                store.Save(goat);

                // Reopen the same file to prove persistence, not a cached object.
                using (GoatStore reopened = CreateStore())
                {
                    Goat stored = reopened.GetGoat(Fixture.OriginalId);

                    Assert.Equal(Fixture.OriginalId, stored.Id);
                    Assert.Equal("Bleating Billy", stored.Name);
                    Assert.Equal("Second line\r\nwith unicode: é 羊 🐐", stored.Description);
                    Assert.Equal(Fixture.AlternatePhoto, stored.Photograph);
                    Assert.True(stored.IsAlive);
                    Assert.Equal(2, stored.Revision);
                }
            }
        }

        [Fact]
        public void Save_InterruptedUpdate_RollsBackToCommittedState()
        {
            using (GoatStore store = CreateStore())
            {
                Goat goat = store.GetGoat(Fixture.OriginalId);
                goat.ApplyEdit("Committed name", "Committed description");
                store.Save(goat);

                // Simulate an interrupted update: begin a transaction, write the
                // new values, then abort without committing.
                using (SqliteConnection connection = new SqliteConnection(
                    "Data Source=" + _databasePath))
                {
                    connection.Open();
                    using (SqliteTransaction transaction = connection.BeginTransaction())
                    {
                        using (SqliteCommand command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText =
                                "UPDATE goat SET name = $name, revision = $revision WHERE id = $id";
                            command.Parameters.AddWithValue("$name", "Interrupted");
                            command.Parameters.AddWithValue("$revision", 99);
                            command.Parameters.AddWithValue("$id", Fixture.OriginalId);
                            command.ExecuteNonQuery();
                        }

                        transaction.Rollback();
                    }
                }

                using (GoatStore reopened = CreateStore())
                {
                    Goat stored = reopened.GetGoat(Fixture.OriginalId);

                    Assert.Equal("Committed name", stored.Name);
                    Assert.Equal("Committed description", stored.Description);
                    Assert.Equal(1, stored.Revision);
                }
            }
        }

        [Fact]
        public void Open_FreshInstance_PreservesPreviouslyStoredData()
        {
            using (GoatStore store = CreateStore())
            {
                Goat goat = store.GetGoat(Fixture.OriginalId);
                goat.ApplyEdit("Persisted name", "Persisted description");
                store.Save(goat);
            }

            // A brand-new store instance over the same file sees the committed data.
            using (GoatStore fresh = CreateStore())
            {
                Goat stored = fresh.GetGoat(Fixture.OriginalId);

                Assert.Equal("Persisted name", stored.Name);
                Assert.Equal(1, stored.Revision);
            }
        }

        [Fact]
        public void Reset_AtNonzeroRevision_RestoresFixtureWithoutRewinding()
        {
            using (GoatStore store = CreateStore())
            {
                Goat goat = store.GetGoat(Fixture.OriginalId);
                goat.Eat();
                store.Save(goat);

                // Alive at 0 becomes Eaten at 1; reset restores the fixture at 2.
                Goat reset = store.ResetFixture();

                Assert.Equal(Fixture.OriginalName, reset.Name);
                Assert.Equal(Fixture.OriginalDescription, reset.Description);
                Assert.Equal(Fixture.OriginalPhoto, reset.Photograph);
                Assert.True(reset.IsAlive);
                Assert.Equal(2, reset.Revision);

                using (GoatStore reopened = CreateStore())
                {
                    Goat stored = reopened.GetGoat(Fixture.OriginalId);

                    Assert.Equal(2, stored.Revision);
                    Assert.True(stored.IsAlive);
                }
            }
        }

        [Fact]
        public void Eat_WhenAlreadyEaten_ConflictsAndLeavesRevisionUnchanged()
        {
            using (GoatStore store = CreateStore())
            {
                Goat goat = store.GetGoat(Fixture.OriginalId);
                goat.Eat();
                store.Save(goat);

                Assert.Throws<GoatStateException>(() => store.EatGoat());

                using (GoatStore reopened = CreateStore())
                {
                    Goat stored = reopened.GetGoat(Fixture.OriginalId);

                    Assert.False(stored.IsAlive);
                    Assert.Equal(1, stored.Revision);
                }
            }
        }
    }
}