using Bogus;
using Coding_Chalange__1.DTOs;
using Coding_Chalange__1.Repository;
using Coding_Chalange__1.Repository.UserRepository;
using System.Threading.Tasks;
namespace Coding_Chalange__1.Services.UserService
{
    public class UserService :IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<User> CreateUserAsync(UserDto userDto)
        {
            return await _userRepository.CreateAsync(Convert(userDto));
        }
        public Task<User?> GetByIdAsync(int id) => _userRepository.GetByIdAsync(id);
        public async Task<bool> CreateBulkUsers(int count)
        {
            var users = new List<UserDto>(capacity:count);
            var fakeUsers = new Faker<UserDto>()
                .StrictMode(true)
                .RuleFor(u => u.Name, f => f.Name.FullName())
                .RuleFor(u => u.Age, f => f.Random.Int(1,100))
                .RuleFor(u => u.Email, (f, u) => f.Internet.Email(firstName: u.Name.Split(' ').FirstOrDefault(), lastName: u.Name.Split(' ').LastOrDefault()))
                .RuleFor(u => u.TimeStamp, f => f.Date.RecentOffset(days: 30).UtcDateTime);
            users.AddRange(fakeUsers.Generate(count));
            foreach (var user in users)
            {
                await CreateUserAsync(user);
            }
            return true;
        }
        public async Task<List<UserDto>>GetAllUsersAsync()
        {
            var users=await _userRepository.GetAllAsync();
            return Convert(users);
        }
        public UserDto Convert(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Age = user.Age,
                TimeStamp=user.TimeStamp
            };
        }
        public User Convert(UserDto user)
        {
            return new User
            {
                Id = user.Id??default,
                Name = user.Name,
                Email = user.Email,
                Age = user.Age,
                TimeStamp=user.TimeStamp??default
            };
        }

        public List<UserDto>Convert(List<User>users)
        {
            var userDtoList = new List<UserDto>();
            foreach(var user in users)
            {
                userDtoList.Add(Convert(user));
            }
            return userDtoList;
        }
    }
}
