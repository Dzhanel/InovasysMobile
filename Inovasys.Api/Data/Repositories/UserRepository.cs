using Dapper;
using Inovasys.Api.Data.Dapper;
using Inovasys.Api.Data.Repositories.Interfaces;
using Inovasys.Api.Models;

namespace Inovasys.Api.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperContext context;
        public UserRepository(DapperContext _context)
        {
            context = _context;
        }
        public async Task<int> CreateAsync(User user)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            const string query = @"
            SELECT
                Id,
                Name,
                Username,
                Email,
                Phone,
                IsActive
            FROM Users
            ORDER BY Id";

            using var connection = context.CreateConnection();
            return await connection.QueryAsync<User>(query);
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            const string query = @"
            SELECT
                Id,
                Name,
                Username,
                Email,
                Phone,
                IsActive
            FROM Users
            WHERE Id = @Id";

            using var connection = context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<User>(
                query,
                new { Id = id });
        }

        public async Task<bool> UpdateAsync(User user)
        {
            const string query = @"
            UPDATE Users
            SET
                Name = @Name,
                Username = @Username,
                Email = @Email,
                Phone = @Phone,
                IsActive = @IsActive
            WHERE Id = @Id";

            using var connection = context.CreateConnection();
            var affectedRows = await connection.ExecuteAsync(query, user);

            return affectedRows > 0;
        }
    }
}
