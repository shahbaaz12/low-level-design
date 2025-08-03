
using SplitWise.Models;

namespace SplitWise.Repositories
{
    public interface ISettleUpStrategy
    {
        List<Transaction> SettleUp(List<Expense> expenses);

    }
}
