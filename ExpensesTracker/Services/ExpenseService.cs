using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using ExpensesTracker.Data;
using ExpensesTracker.Models;
namespace ExpensesTracker.Services
{
    public class ExpenseService
    {
        public static bool AddExpense(decimal amount, int categoryId, DateTime date, string note)
        {
            using (var connection = DBHelper.GetConnection())
            {
                using (var command = new SQLiteCommand("INSERT INTO expenses (amount, category_id, date, note) VALUES (@amount, @categoryId, @date, @note)", connection))
                {
                    command.Parameters.AddWithValue("@amount", amount);
                    command.Parameters.AddWithValue("@categoryId", categoryId);
                    command.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@note", note);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public static bool removeExpense(long expenseId)
        {
            using (var connection = DBHelper.GetConnection())
            {
                using (var command = new SQLiteCommand("DELETE FROM expenses WHERE id = @expenseId", connection))
                {
                    command.Parameters.AddWithValue("@expenseId", expenseId);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public static List<Expense> GetExpensesByMonth(int year, int month)
        {
            using (var connection = DBHelper.GetConnection())
            {
                string start = new DateTime(year,month,1).ToString("yyyy-MM-dd");
                string end = new DateTime(year, month, 1).AddMonths(1).ToString("yyyy-MM-dd");
                using (var command = new SQLiteCommand("SELECT * FROM expenses WHERE date >= @start AND date < @end ORDER BY date DESC", connection))
                {
                    command.Parameters.AddWithValue("@start", start);
                    command.Parameters.AddWithValue("@end", end);
                    using (var reader = command.ExecuteReader())
                    {
                        List<Expense> expenses = new List<Expense>();
                        while (reader.Read())
                        {
                            Expense expense = new Expense
                            {
                                Id = Convert.ToInt64(reader["id"]),
                                Amount = Convert.ToDecimal(reader["amount"]),
                                Category_id = Convert.ToInt32(reader["category_id"]),
                                Date = DateTime.Parse(reader["date"].ToString()),
                                Note = Convert.ToString(reader["note"])
                            };
                            expenses.Add(expense);
                        }
                        return expenses;
                    }
                }
            }
        }

    }
}
