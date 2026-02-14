using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.Interfaces;
using Library.Application.DTOs;

namespace Library.Application.Interfaces
{
   
        public interface IUserRepository
        {
            Task<IEnumerable<UserDto>> GetAllUsersAsync();


            Task<bool> AddUserAsync(UserDto user);

            Task<bool> UpdateUserAsync(UserDto user);

            Task<bool> DeleteUserAsync(string id);
        }
    }


