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
        public async Task<User?> CreateAsync(CreateUserModel user)
        {
            const string query = @"
        INSERT INTO Users (Name, Username, Email, Phone, IsActive, CreatedAt, Password)
        VALUES (@Name, @Username, @Email, @Phone, @IsActive, GETDATE(), '');
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var connection = context.CreateConnection();
            int newId = await connection.ExecuteScalarAsync<int>(query, user);
            return await GetByIdAsync(newId);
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

        public async Task<User?> UpdateAsync(User user)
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
            return affectedRows > 0 ? await GetByIdAsync(user!.Id!) : new User();
        }
    }
}
