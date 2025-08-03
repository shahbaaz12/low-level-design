using SplitWise.Constants;

namespace SplitWise.Models.Dtos
{
    public class SettleUpGroupResponse
    {
        public List<Transaction> Transactions { get; set; }
        public RESPONSE_STATUS ResponseStatus { get; set; }
        public string FailureMessage { get; set; }
    }
}
