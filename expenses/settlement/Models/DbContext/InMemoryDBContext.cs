using AmountSplit.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Models.DbContext
{
    public static class InMemoryDBContext
    {
        public static List<User> Users = new List<User>();
        public static List<Group> Groups = new List<Group>();
        public static List<Expense> Expenses = new List<Expense>();
        public static List<ExpenseDetail> ExpenseDetails = new List<ExpenseDetail>();
        public static List<GroupUser> GroupUsers = new List<GroupUser>();

        public static void Seed()
        {
            // Users
            var user1 = new User("John", "john123");
            user1.Id = 1;
            var user2 = new User("Jane", "jane123");
            user2.Id = 2;
            var user3 = new User("jack", "jack123");
            user3.Id = 3;
            var user4 = new User("jill", "jill123");

            user4.Id = 4;
            Users.AddRange(new List<User> { user1, user2, user3, user4 });

            // Groups
            var group1 = new Group("Office Friends", user1.Id);
            group1.Id = 1;
            Groups.Add(group1);

            // Group Members
            var gu1 = new GroupUser(group1.Id, user1.Id);
            gu1.Id = 1;
            var gu2 = new GroupUser(group1.Id, user2.Id);
            gu2.Id = 2;
            var gu3 = new GroupUser(group1.Id, user3.Id);
            gu3.Id = 3;
            var gu4 = new GroupUser(group1.Id, user4.Id);
            gu4.Id = 4;

            GroupUsers.AddRange(new List<GroupUser> { gu1, gu2, gu3, gu4 });

            // Expenses
            var expense1 = new Expense("Hiking Trip", user1.Id, group1.Id);
            expense1.Id = 1;
            Expenses.Add(expense1);

            // Expense Details
            var ed1 = new ExpenseDetail(user1.Id , 6000, expense1.Id, EXPENSE_TYPE.PAID_BY, "Travel Cost");
            ed1.Id = 1;
            var ed2 = new ExpenseDetail(user2.Id, 3000, expense1.Id, EXPENSE_TYPE.PAID_BY, "Breakfast");
            ed2.Id = 2;
            var ed3 = new ExpenseDetail(user3.Id, 1000, expense1.Id, EXPENSE_TYPE.PAID_BY, "Snacks");
            ed3.Id = 3;
            var ed4 = new ExpenseDetail(user3.Id, 1000, expense1.Id, EXPENSE_TYPE.PAID_BY, "ReturnTrip Cab");
            ed4.Id = 4;

            // Include the fourth participant who paid nothing on the trip.
            var ed5 = new ExpenseDetail(user4.Id, 0, expense1.Id, EXPENSE_TYPE.PAID_BY, "No payment");
            ed5.Id = 5;
            ExpenseDetails.AddRange(new List<ExpenseDetail> { ed1, ed2, ed3, ed4, ed5 });
        }
    }
}
