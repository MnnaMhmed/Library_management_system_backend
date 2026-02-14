using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs;
using Library.Application.Interfaces;
using Library.Application.DTOs;
using Library.Application.Interfaces;

namespace Library.Application.Services
{
   
        public class AuthService
        {
            private readonly IAuthRepository _authRepository;

            public AuthService(IAuthRepository authRepository)
            {
                _authRepository = authRepository;
            }

            public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
            {
                return await _authRepository.LoginAsync(loginDto);
            }

            public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
            {
                return await _authRepository.RegisterAsync(registerDto);
            }
        }
    }


