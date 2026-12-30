using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Models.Dtos
{
    public class SettleGroupResponseDto
    {
        public List<Transaction> Transactions { get; set; }
    }
}
