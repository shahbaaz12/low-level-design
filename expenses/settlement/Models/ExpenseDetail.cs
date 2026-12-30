using AmountSplit.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Models
{
    // It is the entry of the actual expenditure
    public class ExpenseDetail
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int Amount { get; set; }
        public int ExpenseId { get; set; }
        public string Desc { get; set; }
        public EXPENSE_TYPE EXPENSE_TYPE { get; set; }

        public ExpenseDetail(int userId, int amount, int expenseID, EXPENSE_TYPE type, string desc  )
        {
            this.UserId = userId;
            this.Amount = amount;
            this.ExpenseId = expenseID;
            this.EXPENSE_TYPE = type;
            Desc = desc;
        }

        // Navigational properties
        public User User { get; set; }
        public Expense Expense { get; set; }
    }


}
