using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Models
{
    // It represents an event where money is spent
    // by a user group or an individual user
    public class Expense
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public int TotalAmount { get; set; }

        public int GroupId { get; set; } // Fk to Group table

        public int UserId { get; set; } // Fk to User table

        public Expense(string desc, int userId) : this(desc, userId, 0)
        {   
        }
        public Expense(string desc, int userId, int groupId)
        {
            this.Description = desc;
            this.TotalAmount = 0;
            this.UserId = userId;
            this.GroupId = groupId;
        }

        // Navigational properties
        public List<ExpenseDetail> ExpenseDetails { get; set; }
        public Group Group { get; set; }
        public User User { get; set; }

    }
}
