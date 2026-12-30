using AmountSplit.Models.DbContext;
using AmountSplit.Models.Dtos;
using AmountSplit.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Services
{
    public class SettlementService
    {
        private readonly ISettlementStrategy _settlementStrategy;
        public SettlementService()
        {
            _settlementStrategy = new HeapSettlementStrategy();
        }
        public List<Transaction> SettleGroup(int groupId)
        {
            // Get the group
            var grp = InMemoryDBContext.Groups.FirstOrDefault(g => g.Id == groupId);
            if (grp == null) return new List<Transaction>();

            // Get all expenses for the group
            var expenses = InMemoryDBContext.Expenses
                .Where(e => e.GroupId == groupId)
                .ToList();

            // Populate ExpenseDetails with User
            foreach (var expense in expenses)
            {
                expense.ExpenseDetails = InMemoryDBContext.ExpenseDetails
                    .Where(ed => ed.ExpenseId == expense.Id)
                    .Select(ed =>
                    {
                        ed.User = InMemoryDBContext.Users.FirstOrDefault(u => u.Id == ed.UserId);
                        return ed;
                    })
                    .ToList();
            }

            // Call settlement strategy
            return _settlementStrategy.SettleLinear(expenses);
        }

    }
}
