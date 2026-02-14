using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using Library.Application.Interfaces;
using Library.Application.DTOs;
namespace Library.Application.Services
{
        public class UserService
        {
            private readonly IUserRepository _userRepository;

            public UserService(IUserRepository userRepository)
            {
                _userRepository = userRepository;
            }
        public async Task<bool> AddUserAsync(UserDto user)
        {
            return await _userRepository.AddUserAsync(user);
        }
        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
            {
                return await _userRepository.GetAllUsersAsync();
            }

            public async Task<bool> UpdateUserAsync(UserDto user)
            {
                return await _userRepository.UpdateUserAsync(user);
            }

            public async Task<bool> DeleteUserAsync(string id)
            {
                return await _userRepository.DeleteUserAsync(id);
            }

        }
    }

