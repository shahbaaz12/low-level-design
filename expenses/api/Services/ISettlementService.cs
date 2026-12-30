
using SplitWise.Models;

namespace SplitWise.Services
{
    public interface ISettlementService
    {
        public List<Transaction> SettleUpUser(int userId);
        public List<Transaction> SettleUpGroup(int groupId);
    }
}
