using BMS.Models.DbContext;
using BMS.Models.Structure;
using BMS.Services.Contracts;


namespace BMS.Services
{
    internal class UserService : IUserService
    {
        public User GetUserById(int userId)
        {
            return InMemoryDbContext.Users.Where(u => u.Id == userId).FirstOrDefault();
        }
    }
}
