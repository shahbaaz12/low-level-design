using BMS.Models.Structure;

namespace BMS.Services.Contracts
{
    internal interface IUserService
    {
        User GetUserById(int userId);
    }
}