using SplitWise.Models;
using SplitWise.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace SplitWise.Strategies
{
    public class HeapSettleUpStrategy : ISettleUpStrategy
    {
        public List<Transaction> SettleUp(List<Expense> expenses)
        {
            var expensesMap = new Dictionary<User, int>();

            // Step 1: Aggregate net balances
            foreach (var expense in expenses)
            {
                foreach (var userExpense in expense.Expenses)
                {
                    var user = userExpense.User;
                    var amount = userExpense.Amount;

                    if (expensesMap.ContainsKey(user))
                    {
                        expensesMap[user] += amount;
                    }
                    else
                    {
                        expensesMap[user] = amount;
                    }
                }
            }

            // Step 2: Create heaps (priority queues)
            var positiveHeap = new PriorityQueue<KeyValuePair<User, int>, int>(Comparer<int>.Create((a, b) => b.CompareTo(a))); // Max-Heap
            var negativeHeap = new PriorityQueue<KeyValuePair<User, int>, int>(Comparer<int>.Create((a, b) => a.CompareTo(b))); // Min-Heap

            foreach (var entry in expensesMap)
            {
                if (entry.Value > 0)
                {
                    positiveHeap.Enqueue(entry, entry.Value);
                }
                else if (entry.Value < 0)
                {
                    negativeHeap.Enqueue(entry, entry.Value);
                }
            }

            // Step 3: Settle debts
            var settlements = new List<Transaction>();

            while (positiveHeap.Count > 0 && negativeHeap.Count > 0)
            {
                var creditorEntry = positiveHeap.Dequeue();
                var debtorEntry = negativeHeap.Dequeue();

                var creditor = creditorEntry.Key;
                var creditorAmount = creditorEntry.Value;

                var debtor = debtorEntry.Key;
                var debtorAmount = debtorEntry.Value;

                var settleAmount = Math.Min(creditorAmount, -debtorAmount);

                settlements.Add(new Transaction
                {
                    UserFrom = debtor,
                    UserTo = creditor,
                    Amount = settleAmount
                });

                // Update balances
                var newCreditorAmount = creditorAmount - settleAmount;
                var newDebtorAmount = debtorAmount + settleAmount;

                if (newCreditorAmount > 0)
                {
                    positiveHeap.Enqueue(new KeyValuePair<User, int>(creditor, newCreditorAmount), newCreditorAmount);
                }

                if (newDebtorAmount < 0)
                {
                    negativeHeap.Enqueue(new KeyValuePair<User, int>(debtor, newDebtorAmount), newDebtorAmount);
                }
            }

            return settlements;
        }
    }
}
