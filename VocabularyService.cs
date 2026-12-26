using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace ZhongMode
{
    public class VocabularyService
    {
        private readonly string _connectionString;

        public VocabularyService()
        {
            var appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ZhongMode");
            Directory.CreateDirectory(appDataPath);
            var dbPath = Path.Combine(appDataPath, "vocabulary.db");
            _connectionString = $"Data Source={dbPath};Version=3;";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Vocabulary (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Hanzi TEXT NOT NULL UNIQUE,
                        Pinyin TEXT NOT NULL,
                        Meaning TEXT NOT NULL,
                        Example TEXT NOT NULL,
                        DateAdded DATETIME DEFAULT CURRENT_TIMESTAMP
                    )";
                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        public bool AddWord(string hanzi, string pinyin, string meaning, string example)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = @"
                        INSERT INTO Vocabulary (Hanzi, Pinyin, Meaning, Example)
                        VALUES (@hanzi, @pinyin, @meaning, @example)";
                    command.Parameters.AddWithValue("@hanzi", hanzi);
                    command.Parameters.AddWithValue("@pinyin", pinyin);
                    command.Parameters.AddWithValue("@meaning", meaning);
                    command.Parameters.AddWithValue("@example", example);
                    command.ExecuteNonQuery();
                    connection.Close();
                    return true;
                }
            }
            catch (SQLiteException)
            {
                return false;
            }
        }

        public bool RemoveWord(string hanzi)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Vocabulary WHERE Hanzi = @hanzi";
                command.Parameters.AddWithValue("@hanzi", hanzi);
                var rowsAffected = command.ExecuteNonQuery();
                connection.Close();
                return rowsAffected > 0;
            }
        }

        public bool WordExists(string hanzi)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM Vocabulary WHERE Hanzi = @hanzi";
                command.Parameters.AddWithValue("@hanzi", hanzi);
                var count = (long)command.ExecuteScalar();
                connection.Close();
                return count > 0;
            }
        }

        public List<DictionaryEntry> GetAllWords()
        {
            var words = new List<DictionaryEntry>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Hanzi, Pinyin, Meaning, Example FROM Vocabulary ORDER BY DateAdded DESC";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        words.Add(new DictionaryEntry(
                            (string)reader["Hanzi"],
                            (string)reader["Pinyin"],
                            (string)reader["Meaning"],
                            (string)reader["Example"]
                        ));
                    }
                }
                connection.Close();
            }
            return words;
        }
    }

    public sealed record DictionaryEntry(string Hanzi, string Pinyin, string Meaning, string Example);
}
