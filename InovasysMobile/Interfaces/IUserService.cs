using InovasysMobile.Models;

namespace InovasysMobile.Interfaces
{
    public interface IUserService
    {
        Task<List<UserModel>> GetAllAsync();
    }
}
