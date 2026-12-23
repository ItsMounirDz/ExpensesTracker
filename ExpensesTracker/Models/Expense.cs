using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ExpensesTracker.Models
{
    public class Expense
    {
        public long Id { get; set; }
        public decimal Amount { get; set; }
        public int Category_id { get; set; }

        public DateTime Date { get; set; }

        public string Note { get; set; }

    }
}
