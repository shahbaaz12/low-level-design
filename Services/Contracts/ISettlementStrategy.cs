using AmountSplit.Models;
using AmountSplit.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Services.Contracts
{
    public interface ISettlementStrategy
    {
        List<Transaction> SettleLinear(List<Expense> expenses);

    }
}
