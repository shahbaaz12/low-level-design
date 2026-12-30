using SplitWise.Constants;
using System.ComponentModel.DataAnnotations;

namespace SplitWise.Models
{
    public class UserExpense
    {
        public int ID { get; set; }

        public int Amount { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public int ExpenseId { get; set; }
        public Expense? Expense { get; set; }

        [EnumDataType(typeof(EXPENSE_DIRECTION_TYPE))]
        public EXPENSE_DIRECTION_TYPE ExpenseType { get; set; }
    }
}
