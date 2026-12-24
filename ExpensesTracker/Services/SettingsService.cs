using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExpensesTracker.Data;
namespace ExpensesTracker.Services
{
    public class SettingsService
    {

        public static string GetSetting(string key, string defaultValue)
        {
            using ( var connection = DBHelper.GetConnection())
            {
                using ( var command = new SQLiteCommand("SELECT value FROM settings WHERE key = @key", connection))
                {
                    command.Parameters.AddWithValue("@key", key);
                    var result = command.ExecuteScalar();
                    return result != null ? result.ToString() : defaultValue;
                }
            }
        }

        public static bool SetSetting(string key, string value)
        {
            using (var connection = DBHelper.GetConnection())
            {
                using (var command = new SQLiteCommand("INSERT OR REPLACE INTO settings (key, value) VALUES (@key, @value)", connection))
                {
                    command.Parameters.AddWithValue("@key", key);
                    command.Parameters.AddWithValue("@value", value);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}
