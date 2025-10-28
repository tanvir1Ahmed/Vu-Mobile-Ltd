using Coding_Chalange__1.DTOs;
using Coding_Chalange__1.Repository;

namespace Coding_Chalange__1.Services.UserService
{
    public interface IUserService
    {
        Task<User> CreateUserAsync(UserDto dto);
        Task<User?> GetByIdAsync(int id);
        Task<bool> CreateBulkUsers(int count);
        Task<List<UserDto>> GetAllUsersAsync();
    }
}
