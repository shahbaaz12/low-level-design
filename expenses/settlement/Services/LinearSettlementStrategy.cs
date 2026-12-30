using AmountSplit.Models;
using AmountSplit.Models.Dtos;
using AmountSplit.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AmountSplit.Services
{
    public class LinearSettlementStrategy : ISettlementStrategy
    {
        public List<Transaction> SettleLinear(List<Expense> expenses)
        {
            var transactions = new List<Transaction>();

            // Step 1: Get all unique users in these expenses
            var users = expenses
                .SelectMany(e => e.ExpenseDetails)
                .Select(ed => ed.User)
                .Distinct()
                .ToList();

            int userCount = users.Count;

            // Step 2: Calculate total spent
            int totalSpent = expenses.SelectMany(e => e.ExpenseDetails)
                                     .Sum(ed => ed.Amount);

            int sharePerUser = totalSpent / userCount; // Equal split

            // Step 3: Compute net balances (Paid - Share)
            var netBalance = new Dictionary<User, int>();
            foreach (var user in users)
            {
                int paid = expenses.SelectMany(e => e.ExpenseDetails)
                                   .Where(ed => ed.User == user)
                                   .Sum(ed => ed.Amount);
                netBalance[user] = paid - sharePerUser; // positive = should receive, negative = owes
            }

            // Step 4: Linear settlement
            var userList = netBalance.Keys.ToArray();
            int size = userList.Length;

            for (int i = 0; i < size - 1; i++)
            {
                var currentUser = userList[i];
                var nextUser = userList[i + 1];
                int currentBalance = netBalance[currentUser];
                int nextBalance = netBalance[nextUser];

                if (currentBalance == 0) continue; // already settled

                var txn = new Transaction();

                if (currentBalance < 0)
                {
                    txn.From = currentUser;
                    txn.To = nextUser;
                    txn.Amount = Math.Min(Math.Abs(currentBalance), nextBalance);
                    transactions.Add(txn);

                    netBalance[nextUser] = nextBalance + currentBalance;
                }
                else if (currentBalance > 0)
                {
                    txn.From = nextUser;
                    txn.To = currentUser;
                    txn.Amount = Math.Min(currentBalance, Math.Abs(nextBalance));
                    transactions.Add(txn);

                    netBalance[nextUser] = nextBalance + currentBalance;
                }
            }

            return transactions;
        }
    }

}