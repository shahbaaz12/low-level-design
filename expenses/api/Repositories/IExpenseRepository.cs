using SplitWise.Models;

namespace SplitWise.Repositories
{
    public interface IExpenseRepository
    {
        public List<Expense> FindAllByGroup(Group group);
    }
}
