using System.Threading.Tasks;

namespace Coding_Chalange__1.Repository.UserRepository
{
    public interface IUserRepository
    {
        Task<User> CreateAsync(User user);
        Task<User?> GetByIdAsync(int id);
        Task<List<User>> GetAllAsync();
    }
}
