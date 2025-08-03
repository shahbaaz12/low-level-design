using Microsoft.AspNetCore.Mvc;
using SplitWise.Constants;
using SplitWise.Models.Dtos;
using SplitWise.Services;

namespace SplitWise.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettlementController : Controller
    {
        private readonly ISettlementService _settleUpService;

        public SettlementController(ISettlementService settleUpService)
        {
            _settleUpService = settleUpService;
        }
        [HttpPost("user")]
        public ActionResult<SettleUpUserResponse> SettleUpUser(SettleUpUserRequest request)
        {
            var response = new SettleUpUserResponse();
            try
            {
                var transactions = _settleUpService.SettleUpUser(request.UserId);
                response.Transactions = transactions;
                response.ResponseStatus = RESPONSE_STATUS.SUCCESS;
            }
            catch (Exception ex)
            {
                response.ResponseStatus = RESPONSE_STATUS.FAILURE;
                response.FailureMessage = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("group")]
        public ActionResult<SettleUpGroupResponse> SettleUpGroup(SettleUpGroupRequest request)
        {
            var response = new SettleUpGroupResponse();
            try
            {
                var transactions = _settleUpService.SettleUpGroup(request.GroupId);
                response.Transactions = transactions;
                response.ResponseStatus = RESPONSE_STATUS.SUCCESS;
            }
            catch (Exception ex)
            {
                response.ResponseStatus = RESPONSE_STATUS.FAILURE;
                response.FailureMessage = ex.Message;
            }
            return Ok(response);
        }
    }
}
