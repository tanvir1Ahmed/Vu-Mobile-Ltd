using Coding_Chalange__1.DTOs;
using Coding_Chalange__1.Repository;
using Coding_Chalange__1.Services.UserService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;

namespace Coding_Chalange__1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMemoryCache _memoryCache;

        public UserController(IUserService userService,IMemoryCache memoryCache)
        {
            _userService = userService;
            _memoryCache = memoryCache;
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] UserDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var created = await _userService.CreateUserAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        [HttpPost("create-bulk-users")]
        public async Task<IActionResult> CreateBulkUsers()
        {
            await _userService.CreateBulkUsers(10000);
            return Ok();
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user is null) return NotFound();
            return Ok(user);
        }
        [HttpGet("fetch-users")]
        public async Task<IActionResult> FetchUsers()
        {
            const string cacheKey = "all_users";

            if (!_memoryCache.TryGetValue(cacheKey, out var usersObj) || usersObj is not List<UserDto> users)
            {
                users = await _userService.GetAllUsersAsync();
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(1))   
                    .SetSlidingExpiration(TimeSpan.FromSeconds(30));  
                _memoryCache.Set(cacheKey, users, cacheEntryOptions);
            }
            return Ok(users);
        }
    }
}
