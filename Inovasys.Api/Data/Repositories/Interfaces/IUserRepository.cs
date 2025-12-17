using Inovasys.Api.Models;

namespace Inovasys.Api.Data.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User?> CreateAsync(CreateUserModel user);
        Task<User?> UpdateAsync(User user);
    }
}
