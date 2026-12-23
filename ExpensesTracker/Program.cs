using ExpensesTracker.Data;
using ExpensesTracker.Services;
using ExpensesTracker.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace ExpensesTracker
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            DBHelper.InitiateDatabase();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var login = new LoginForm();
            login.SignInHandler = async (username, password, remember) =>
            {
                bool attempt = AuthService.Login(username, password);
                if (attempt)
                {
                    return null;
                }
                else
                {
                    return "Invalid Username or password";
                }
            };

                if (login.ShowDialog() == DialogResult.OK)
                {

               
                Application.Run(new MainForm());
            }
        }
    }
}
