using AmountSplit.Models;
using AmountSplit.Models.Dtos;
using AmountSplit.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Services
{
    public class HeapSettlementStrategy : ISettlementStrategy
    {
        public List<Transaction> SettleLinear(List<Expense> expenses)
        {
            // Step 1: Build a map of user → net amount (how much they paid vs owed)
            var expensesMap = new Dictionary<User, int>();

            foreach (var expense in expenses)
            {
                foreach (var expenseUser in expense.ExpenseDetails)
                {
                    if (expensesMap.ContainsKey(expenseUser.User))
                    {
                        expensesMap[expenseUser.User] += expenseUser.Amount;
                    }
                    else
                    {
                        expensesMap[expenseUser.User] = expenseUser.Amount;
                    }
                }
            }

            // Split the total among participants, allocating any remainder by user ID.
            if (expensesMap.Count == 0) return new List<Transaction>();
            int share = Math.DivRem(expensesMap.Values.Sum(), expensesMap.Count, out int remainder);
            foreach (var user in expensesMap.Keys.OrderBy(u => u.Id).ToArray())
            {
                expensesMap[user] -= share + (remainder > 0 ? 1 : 0);
                if (remainder > 0) remainder--;
            }

            // Step 2: Create two priority queues (heaps)
            // Max-heap for users who should RECEIVE money (positive balances)
            var positiveHeap = new PriorityQueue<KeyValuePair<User, int>, int>(
                Comparer<int>.Create((a, b) => b.CompareTo(a)) // descending order
            );

            // Min-heap for users who OWE money (negative balances)
            var negativeHeap = new PriorityQueue<KeyValuePair<User, int>, int>(
                Comparer<int>.Create((a, b) => a.CompareTo(b)) // ascending order
            );

            // Step 3: Push users into appropriate heaps
            foreach (var kvp in expensesMap)
            {
                if (kvp.Value > 0)
                {
                    positiveHeap.Enqueue(kvp, kvp.Value);
                }
                else if (kvp.Value < 0)
                {
                    negativeHeap.Enqueue(kvp, kvp.Value);
                }
            }

            var settlements = new List<Transaction>();

            // Step 4: Process until all debts are settled
            while (positiveHeap.Count > 0 && negativeHeap.Count > 0)
            {
                var positive = positiveHeap.Dequeue();
                var negative = negativeHeap.Dequeue();

                var receiver = positive.Key;  // Person who should receive
                var payer = negative.Key;     // Person who should pay

                // The actual amount to settle between them
                int settlementAmount = Math.Min(positive.Value, -negative.Value);

                // Record the transaction
                settlements.Add(new Transaction
                {
                    From = payer,
                    To = receiver,
                    Amount = settlementAmount
                });

                // Update balances after this transaction
                int positiveRemaining = positive.Value - settlementAmount;
                int negativeRemaining = negative.Value + settlementAmount;

                // If they still have remaining balance, reinsert into heap
                if (positiveRemaining > 0)
                {
                    positiveHeap.Enqueue(
                        new KeyValuePair<User, int>(receiver, positiveRemaining),
                        positiveRemaining
                    );
                }

                if (negativeRemaining < 0)
                {
                    negativeHeap.Enqueue(
                        new KeyValuePair<User, int>(payer, negativeRemaining),
                        negativeRemaining
                    );
                }
            }

            return settlements;
        }
    }
}
