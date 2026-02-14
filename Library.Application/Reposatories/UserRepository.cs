using Library.Application.DTOs;
using Library.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Library.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly List<UserDto> _users = new();

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            return await Task.FromResult(_users);
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            return await Task.FromResult(_users.FirstOrDefault(u => u.Id == id.ToString()));
        }

        public async Task<bool> AddUserAsync(UserDto user)
        {
            _users.Add(user);
            return await Task.FromResult(true);
        }

        public async Task<bool> UpdateUserAsync(UserDto user)
        {
            var existing = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existing == null) return false;

            existing.FirstName = user.FirstName;
            existing.Email = user.Email;
            existing.Role = user.Role;
            return await Task.FromResult(true);
        }

        public async Task<bool> DeleteUserAsync(string id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id.ToString());
            if (user == null) return false;

            _users.Remove(user);
            return await Task.FromResult(true);
        }
    }
}
