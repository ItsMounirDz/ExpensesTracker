using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.Data;
using System.IO;
namespace ExpensesTracker.Data
{
    public static class DBHelper
    {
        public static SQLiteConnection GetConnection()
        {
            string connectionString = "Data Source=Data\\expenses.db;Version=3;";

            if (!File.Exists("Data\\expenses.db"))
            {
                SQLiteConnection connection = new SQLiteConnection(connectionString);
                connection.Open();
                SQLiteCommand command = new SQLiteCommand(File.ReadAllText("Data\\schema.sql"), connection);
                command.ExecuteNonQuery();
                SeedCatogories(connection);
                SeedUsers(connection);
                return connection;
            }
            
            
            else
            {
                SQLiteConnection connection = new SQLiteConnection(connectionString);
                connection.Open();
                SQLiteCommand command = new SQLiteCommand("PRAGMA foreign_keys = ON;", connection);
                SeedCatogories(connection);
                SeedUsers(connection);
                command.ExecuteNonQuery();
                return connection;
            }
        }

        public static void SeedCatogories(SQLiteConnection connection)
        {
            
                var command = new SQLiteCommand("SELECT COUNT(*) FROM categories", connection);
                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                {
                    return; // Categories already seeded
                }
                string[] categories = { "Food", "Transportation", "Entertainment", "Utilities", "Healthcare", "Education", "Shopping", "Travel", "Miscellaneous" };
                foreach (var category in categories)
                {
                    using (command = new SQLiteCommand("INSERT INTO categories (Name) VALUES (@name)", connection))
                    {
                        command.Parameters.AddWithValue("@name", category);
                        command.ExecuteNonQuery();
                    }
                }
         }
            
        public static void SeedUsers(SQLiteConnection connection)
        {
            var command = new SQLiteCommand("SELECT COUNT(*) FROM users", connection);
            if (Convert.ToInt32(command.ExecuteScalar()) > 0)
            {
                return; // Users already seeded
            }
            using (command = new SQLiteCommand("INSERT INTO users (username, password) VALUES (@username, @password)", connection))
            {
                command.Parameters.AddWithValue("@username", "admin");
                command.Parameters.AddWithValue("@password", BCrypt.Net.BCrypt.HashPassword("admin123"));
                command.ExecuteNonQuery();
            }
        }

    }
}
