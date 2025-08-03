using SplitWise.Constants;
using SplitWise.Models;

public class Expense
{
    public int ID { get; set; }
    public string Description { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int TotalAmount { get; set; }

    public EXPENSE_TYPE Type { get; set; }  

    public List<UserExpense> Expenses { get; set; }

    public int GroupId { get; set; }
    public Group? Group { get; set; }
}
