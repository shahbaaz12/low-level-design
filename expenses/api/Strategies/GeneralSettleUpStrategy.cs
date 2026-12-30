using SplitWise.Models;
using SplitWise.Repositories;
using System;
using System.Collections.Generic;

namespace SplitWise.Strategies
{
    public class GeneralSettleUpStrategy : ISettleUpStrategy
    {
        public List<Transaction> SettleUp(List<Expense> expenses)
        {
            var expenseMap = new Dictionary<User, int>();

            // 1. Aggregate net balances
            foreach (var expense in expenses)
            {
                foreach (var userExpense in expense.Expenses)
                {
                    var user = userExpense.User;
                    var amount = userExpense.Amount;

                    if (expenseMap.ContainsKey(user))
                        expenseMap[user] += amount;
                    else
                        expenseMap[user] = amount;
                }
            }

            // Optional: Log balances
            foreach (var entry in expenseMap)
            {
                Console.WriteLine($"{entry.Key.Name}: {entry.Value}");
            }

            var transactions = new List<Transaction>();
            var users = new List<User>(expenseMap.Keys);

            // 2. Pair adjacent users to settle
            for (int i = 0; i < users.Count - 1; i++)
            {
                var currentUser = users[i];
                var nextUser = users[i + 1];
                var currentBalance = expenseMap[currentUser];

                if (currentBalance == 0)
                    continue;

                var transaction = new Transaction();

                if (currentBalance < 0)
                {
                    transaction.UserFrom = currentUser;
                    transaction.UserTo = nextUser;
                    transaction.Amount = Math.Abs(currentBalance);
                }
                else
                {
                    transaction.UserFrom = nextUser;
                    transaction.UserTo = currentUser;
                    transaction.Amount = Math.Abs(currentBalance);
                }

                transactions.Add(transaction);

                // Carry forward balance to next user
                expenseMap[nextUser] += currentBalance;
            }

            return transactions;
        }
    }
}
