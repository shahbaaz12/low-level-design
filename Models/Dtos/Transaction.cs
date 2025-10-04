using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Models.Dtos
{
    public class Transaction
    {
        public User To { get; set; }
        public User From { get; set; }
        public int Amount { get; set; }

        public override string ToString()
        {
           return $"User {From.Name} pays User {To.Name} amount {Amount}";
        }
    }
}
