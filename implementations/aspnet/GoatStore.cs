using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace CyberAus.Goat
{
    /// <summary>
    /// SQLite persistence for the single Goat record. All values are bound as
    /// parameters and every write commits the row and its revision together in
    /// one transaction, so an interrupted update leaves only the committed
    /// change. The store seeds the initial fixture on first open and never
    /// rewinds the revision on reset.
    /// </summary>
    public class GoatStore : IDisposable
    {
        private const int GoatId = 1;

        private readonly string _connectionString;
        private bool _disposed;

        /// <summary>Creates a store over the database file at the given path.</summary>
        public GoatStore(string databasePath)
        {
            if (databasePath == null)
            {
                throw new ArgumentNullException("databasePath");
            }

            string directory = Path.GetDirectoryName(databasePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            _connectionString = "Data Source=" + databasePath;
            EnsureSchemaAndSeed();
        }

        private SqliteConnection OpenConnection()
        {
            SqliteConnection connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }

        private void EnsureSchemaAndSeed()
        {
            using (SqliteConnection connection = OpenConnection())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    "CREATE TABLE IF NOT EXISTS goat (" +
                    "id INTEGER PRIMARY KEY, " +
                    "name TEXT NOT NULL, " +
                    "description TEXT NOT NULL, " +
                    "photograph BLOB NOT NULL, " +
                    "is_alive INTEGER NOT NULL, " +
                    "revision INTEGER NOT NULL)";
                command.ExecuteNonQuery();

                command.CommandText = "SELECT COUNT(*) FROM goat WHERE id = $id";
                command.Parameters.AddWithValue("$id", GoatId);
                long count = (long)command.ExecuteScalar();
                if (count > 0)
                {
                    return;
                }

                command.Parameters.Clear();
                command.CommandText =
                    "INSERT INTO goat (id, name, description, photograph, is_alive, revision) " +
                    "VALUES ($id, $name, $description, $photograph, $is_alive, $revision)";
                command.Parameters.AddWithValue("$id", GoatId);
                command.Parameters.AddWithValue("$name", GoatFixture.Name);
                command.Parameters.AddWithValue("$description", GoatFixture.Description);
                command.Parameters.AddWithValue("$photograph", GoatFixture.Photograph);
                command.Parameters.AddWithValue("$is_alive", 1);
                command.Parameters.AddWithValue("$revision", 0);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>Reads the single goat record by its identifier.</summary>
        public Goat GetGoat(int id)
        {
            using (SqliteConnection connection = OpenConnection())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT id, name, description, photograph, is_alive, revision FROM goat WHERE id = $id";
                command.Parameters.AddWithValue("$id", id);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return ReadGoat(reader);
                }
            }
        }

        /// <summary>Searches the stored goat by an exact bound name value.</summary>
        public Goat SearchGoat(string name)
        {
            using (SqliteConnection connection = OpenConnection())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT id, name, description, photograph, is_alive, revision FROM goat WHERE name = $name";
                command.Parameters.AddWithValue("$name", name ?? string.Empty);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return ReadGoat(reader);
                }
            }
        }

        /// <summary>Counts the stored goat rows.</summary>
        public int CountGoats()
        {
            using (SqliteConnection connection = OpenConnection())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT COUNT(*) FROM goat";
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        /// <summary>
        /// Commits the record and its revision together in one transaction. The
        /// row is replaced wholesale so a rejected or interrupted write cannot
        /// leave a partially applied change.
        /// </summary>
        public void Save(Goat goat)
        {
            if (goat == null)
            {
                throw new ArgumentNullException("goat");
            }

            using (SqliteConnection connection = OpenConnection())
            using (SqliteTransaction transaction = connection.BeginTransaction())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText =
                    "UPDATE goat SET name = $name, description = $description, " +
                    "photograph = $photograph, is_alive = $is_alive, revision = $revision WHERE id = $id";
                command.Parameters.AddWithValue("$id", goat.Id);
                command.Parameters.AddWithValue("$name", goat.Name);
                command.Parameters.AddWithValue("$description", goat.Description);
                command.Parameters.AddWithValue("$photograph", goat.Photograph);
                command.Parameters.AddWithValue("$is_alive", goat.IsAlive ? 1 : 0);
                command.Parameters.AddWithValue("$revision", goat.Revision);
                command.ExecuteNonQuery();

                transaction.Commit();
            }
        }

        /// <summary>
        /// Applies the Alive to Eaten transition and commits it. A repeat Eat on
        /// an already eaten goat raises a state conflict and changes nothing.
        /// </summary>
        public Goat EatGoat()
        {
            using (SqliteConnection connection = OpenConnection())
            using (SqliteTransaction transaction = connection.BeginTransaction())
            {
                Goat goat;
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText =
                        "SELECT id, name, description, photograph, is_alive, revision FROM goat WHERE id = $id";
                    command.Parameters.AddWithValue("$id", GoatId);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("The goat record is missing.");
                        }

                        goat = ReadGoat(reader);
                    }
                }

                if (!goat.IsAlive)
                {
                    transaction.Rollback();
                    throw new GoatStateException("The goat has already been eaten.");
                }

                goat.Eat();
                SaveWithin(goat, connection, transaction);
                transaction.Commit();
                return goat;
            }
        }

        /// <summary>
        /// Restores the initial fixture values and Alive state. The revision
        /// advances by one and is never rewound, so prior changes stay visible.
        /// </summary>
        public Goat ResetFixture()
        {
            using (SqliteConnection connection = OpenConnection())
            using (SqliteTransaction transaction = connection.BeginTransaction())
            {
                Goat goat;
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText =
                        "SELECT id, name, description, photograph, is_alive, revision FROM goat WHERE id = $id";
                    command.Parameters.AddWithValue("$id", GoatId);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("The goat record is missing.");
                        }

                        goat = ReadGoat(reader);
                    }
                }

                goat.Reset(GoatFixture.Name, GoatFixture.Description, GoatFixture.Photograph);
                SaveWithin(goat, connection, transaction);
                transaction.Commit();
                return goat;
            }
        }

        private static void SaveWithin(Goat goat, SqliteConnection connection, SqliteTransaction transaction)
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText =
                    "UPDATE goat SET name = $name, description = $description, " +
                    "photograph = $photograph, is_alive = $is_alive, revision = $revision WHERE id = $id";
                command.Parameters.AddWithValue("$id", goat.Id);
                command.Parameters.AddWithValue("$name", goat.Name);
                command.Parameters.AddWithValue("$description", goat.Description);
                command.Parameters.AddWithValue("$photograph", goat.Photograph);
                command.Parameters.AddWithValue("$is_alive", goat.IsAlive ? 1 : 0);
                command.Parameters.AddWithValue("$revision", goat.Revision);
                command.ExecuteNonQuery();
            }
        }

        private static Goat ReadGoat(SqliteDataReader reader)
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            string description = reader.GetString(2);
            byte[] photograph = (byte[])reader["photograph"];
            bool isAlive = reader.GetInt32(4) != 0;
            int revision = reader.GetInt32(5);

            // Rehydrate through the model's own transitions so a reopened record
            // matches the in-memory invariants: Eat once if the stored state is
            // Eaten, then advance the revision to the stored value.
            Goat goat = new Goat(id, name, description, photograph);
            if (!isAlive)
            {
                goat.Eat();
            }

            int delta = revision - goat.Revision;
            for (int i = 0; i < delta; i++)
            {
                goat.ApplyEdit(name, description);
            }

            return goat;
        }

        /// <summary>Releases the store resources.</summary>
        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }
    }
}