using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Models.Dtos
{
    public class ExpenseDetailRequestDto
    {
        public int UserId { get; set; }
        public int Amount { get; set; }
        public int ExpenseId { get; set; }
        public string ExpenseType { get; set; }
    }
}
