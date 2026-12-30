using System.Transactions;

namespace SplitWise.Strategies
{
    public interface SettleUpStrategies
    {
        public List<Transaction> SettleUp(List<Expense> expenses);
    }
}
