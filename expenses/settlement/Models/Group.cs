using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int AdminId { get; set; } // Fk to User table

        public Group(string name, int adminUserId)
        {
            this.Name = name;
            this.AdminId = adminUserId;
        }

        // Navigational properties
        public User Admin { get; set; }
        public List<User> Users { get; set; }
        public List<Expense> Expenses { get; set; }
    }
}
