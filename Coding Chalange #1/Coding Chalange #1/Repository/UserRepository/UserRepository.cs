using Bogus.DataSets;
using Dapper;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using System.Threading.Tasks;

namespace Coding_Chalange__1.Repository.UserRepository
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnection _connection;

        public UserRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<User> CreateAsync(User user)
        {
            const string sql = @"
INSERT INTO Users (Name, Age, Email, TimeStamp)
VALUES (@Name, @Age, @Email, @TimeStamp);
SELECT last_insert_rowid();";

            user.TimeStamp = DateTime.UtcNow;

            var id = await _connection.ExecuteScalarAsync<long>(sql, new
            {
                user.Name,
                user.Age,
                user.Email,
                user.TimeStamp
            });
            user.Id = (int)id;
            return user;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            const string sql = "SELECT Id, Name, Age, Email, TimeStamp FROM Users WHERE Id = @Id";
            return await _connection.QuerySingleOrDefaultAsync<User>(sql, new { Id = id });
        }
        public async Task<List<User>>GetAllAsync()
        {
            const string sql= "SELECT * FROM Users";
            var users= await _connection.QueryAsync<User>(sql);
            return users.ToList();
        }
    }
}
