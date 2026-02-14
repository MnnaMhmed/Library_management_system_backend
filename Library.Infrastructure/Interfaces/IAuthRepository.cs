using System.Threading.Tasks;
using Library.Application.DTOs;
using Library.Application.Interfaces;
using Library.Application.DTOs;


namespace Library.Application.Interfaces
{
    public interface IAuthRepository
    {
        ValueTask<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        ValueTask<AuthResponseDto> LoginAsync(LoginDto loginDto);
        ValueTask<bool> LogoutAsync(string userId);
        ValueTask<UserDto?> GetUserByIdAsync(string userId);
    }
}
