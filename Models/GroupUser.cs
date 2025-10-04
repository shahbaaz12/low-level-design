using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Models
{
    public class GroupUser
    {
        public int Id { get; set; }
        public int GroupId { get; set; } //Fk to Group table
        public int UserId { get; set; } //Fk to User table

        public GroupUser(int groupId, int userId)
        {
            this.GroupId = groupId;
            this.UserId = userId;
        }
    }
}
