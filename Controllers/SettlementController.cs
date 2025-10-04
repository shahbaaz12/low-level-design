using AmountSplit.Models.Dtos;
using AmountSplit.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmountSplit.Controllers
{

    public class SettlementController
    {
        private readonly SettlementService settlementService;

        public SettlementController()
        {
            settlementService = new SettlementService();
        }

        public GlobalResponseDto<List<Transaction>> SettleGroup(SettleGroupRequestDto request)
        {
            var response = new GlobalResponseDto<List<Transaction>>();

            List<Transaction> transactions = settlementService.SettleGroup(request.GroupId);
            response.Data = transactions;
            response.Status = 200; // OK

            return response;

        }
    }
}
