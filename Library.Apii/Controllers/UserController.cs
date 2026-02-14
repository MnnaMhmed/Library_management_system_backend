using Library.Application.DTOs;
using Library.Application.Interfaces;
using Library.Application.Interfaces.Library.Application.Interfaces;
using Library.Domain.Entities;
using Library.Infrastructure.Data;
using Library.Infrastructure.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Library.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly LibraryDbContext _dbContext;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IHubContext<NotificationHub> _hubContext;

        public UsersController(LibraryDbContext dbContext, IJwtTokenGenerator jwtTokenGenerator, IHubContext<NotificationHub> hubContext)
        {
            _dbContext = dbContext;
            _jwtTokenGenerator = jwtTokenGenerator;
            _hubContext = hubContext;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (registerDto == null)
                return BadRequest("User data is required.");

            var existingUser = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == registerDto.Email);
            if (existingUser != null)
                return BadRequest("User already exists");

            var user = new User
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.lastName,
                Email = registerDto.Email,
                Password = registerDto.Password
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            await _hubContext.Clients.Group("Admins")
                .SendAsync("ReceiveNotification", $"New user added: {user.FirstName} {user.LastName}");

            return Ok("User registered successfully");
        }







        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto login)
        {
            if (login == null || string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.Password))
                return BadRequest("Email and password are required.");

            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u =>
                    u.Email != null && u.Email == login.Email &&
                    u.Password != null && u.Password == login.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var token = _jwtTokenGenerator.GenerateToken(user);

            var isAdmin = !string.IsNullOrEmpty(user.Email) && user.Email.StartsWith("admin");

            return Ok(new
            {
                token,
                fullName = $"{user.FirstName ?? ""} {user.LastName ?? ""}".Trim(),
                email = user.Email,
                role = isAdmin ? "Admin" : "User",
                redirectPage = isAdmin ? "Dashboard" : "Home"
            });
        }



        [Authorize(Roles = "Admin")]
        [HttpPost("add-user")]
        public async Task<IActionResult> AddUser([FromBody] User user)
        {
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            await _hubContext.Clients.Group("Admins")
                .SendAsync("ReceiveNotification", $"New user added: {user.FirstName} {user.LastName}");

            return Ok(new { message = "User added successfully" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete-user/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _dbContext.Users.FindAsync(id);
            if (user == null) return NotFound("User not found.");

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully" });
        }
    }
}
