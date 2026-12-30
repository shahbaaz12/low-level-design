using SplitWise.Models;
using SplitWise.Repositories;
using SplitWise.Services;

public class SettleUpService : ISettlementService
{
    private readonly IGroupRepository _groupRepository;
    private readonly IExpenseRepository _expenseRepository;
    private readonly ISettleUpStrategy _settleUpStrategy;

    public SettleUpService(
        IGroupRepository groupRepository,
        IExpenseRepository expenseRepository,
        ISettleUpStrategy settleUpStrategy)
    {
        _groupRepository = groupRepository;
        _expenseRepository = expenseRepository;
        _settleUpStrategy = settleUpStrategy;
    }

    public List<Transaction> SettleUpUser(int userId)
    {
        // TODO: implement the same logic as Java:
        // 1. Check if user exists
        // 2. Get UserExpenses for user
        // 3. From those, get related Expenses
        // 4. Use _settleUpStrategy to process
        // 5. Return transactions only for the user
        return new List<Transaction>(); // Replace with real logic
    }

    public List<Transaction> SettleUpGroup(int groupId)
    {
        var group = _groupRepository.FindById(groupId);
        if (group == null)
        {
            throw new Exception("Group not found");
        }

        var expenses = _expenseRepository.FindAllByGroup(group);
        return _settleUpStrategy.SettleUp(expenses);
    }

   
}
