using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using ExpensesTracker.Models;
using ExpensesTracker.Data;

namespace ExpensesTracker.Services
{
    public class CategoryService
    {
        public static List<Category> GetAll()
        {
            using (var connection = DBHelper.GetConnection())
            {
                using (var command = new SQLiteCommand("SELECT * FROM categories", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        List<Category> categories = new List<Category>();
                        while (reader.Read())
                        {
                            Category category = new Category
                            {
                                Id = Convert.ToInt64(reader["id"]),
                                Name = reader["name"].ToString()
                            };
                            categories.Add(category);
                        }
                        return categories;
                    }
                }
            }
        }
    }
}
