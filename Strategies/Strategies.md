# Settle-Up Strategies in SplitWise

In the context of expense sharing and debt resolution, two different **settle-up strategies** can be used to calculate the minimum number of transactions required to balance debts among users:

---

## HeapSettleUpStrategy (Optimized Settlement)

### Overview:
- This strategy uses **priority queues (heaps)** to match the users who owe money (debtors) with users who are owed money (creditors).
- It minimizes the number of transactions by always pairing the user with the **largest debt** with the user with the **largest credit**.

### How it works:
1. All users' net balances are calculated.
2. Two heaps are created:
   - **Positive heap** for users owed money.
   - **Negative heap** for users who owe money.
3. Iteratively, the largest debtor and largest creditor are matched until all balances are settled.

### Pros:
- Produces fewer and more efficient transactions.
- Fair and optimized.

### Cons:
- Slightly more complex to implement.

> **Best used when:** You want optimal debt reduction with minimum transfers.

---

## GeneralSettleUpStrategy (Naive/Sequential Settlement)

### Overview:
- This strategy goes through the list of users and simply settles each user’s balance with the next user in sequence.
- It’s more like a **chain reaction** approach, passing balances forward.

### How it works:
1. Calculate net balances for all users.
2. Loop through the list of users.
3. Each user settles with the next one based on their balance.
4. Balance is forwarded to the next settlement step.

### Pros:
- Simple and easy to trace.
- Useful for debugging or deterministic results.

### Cons:
- May create **more transactions** than necessary.
- Not as fair or optimized.

> **Best used when:** Simplicity or predictability is more important than efficiency.

---

## Summary Table

| Strategy                 | Optimized | Simpler | Fewer Transactions | Fairness |
|--------------------------|-----------|---------|---------------------|----------|
| HeapSettleUpStrategy     | ✅        | ❌      | ✅                  | ✅       |
| GeneralSettleUpStrategy  | ❌        | ✅      | ❌                  | ❌       |
