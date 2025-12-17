using InovasysMobile.Models;

namespace InovasysMobile.Interfaces
{
    public interface IUserService
    {
        Task<List<UserModel>> GetAllAsync();
        Task<UserModel?> CreateAsync(CreateUserModel user);
        Task<UserModel> UpdateAsync(int id, UserModel user);
    }
}
