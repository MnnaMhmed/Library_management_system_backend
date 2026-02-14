using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Application.Interfaces;
using Library.Application.DTOs;

using Library.Application.DTOs;
using Library.Domain.Entities;



namespace Library.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly List<UserDto> _users = new();

        public async ValueTask<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            var newUser = new UserDto
            {
                Id = Guid.NewGuid().ToString(),
                FirstName = registerDto.FirstName,
                Email = registerDto.Email,
                Password = registerDto.Password,
                Role = "User"
            };

            _users.Add(newUser);

            var response = new AuthResponseDto
            {
                Email = newUser.Email,
                Token = $"fake-jwt-token-{newUser.Id}",
                Message = "Registration successful"
            };

            return await ValueTask.FromResult(response);
        }

        public async ValueTask<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = _users.FirstOrDefault(u => u.Email == loginDto.Email && u.Password == loginDto.Password);
            if (user == null)
            {
                return await ValueTask.FromResult(new AuthResponseDto
                {
                    Message = "Invalid credentials",
                    Token = string.Empty
                });
            }

            var response = new AuthResponseDto
            {
                Email = user.Email,
                Token = $"fake-jwt-token-{user.Id}",
                Message = "Login successful"
            };

            return await ValueTask.FromResult(response);
        }

        public async ValueTask<bool> LogoutAsync(string userId)
        {
            return await ValueTask.FromResult(true);
        }

        public async ValueTask<UserDto?> GetUserByIdAsync(string userId)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);
            return await ValueTask.FromResult(user);
        }
    }
}
