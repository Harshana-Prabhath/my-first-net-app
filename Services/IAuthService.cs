using my_first_app.DTO;
using my_first_app.DTO.Auth;
namespace my_first_app.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterUserAsync(RegisterDto registerDto);

        Task<AuthResponseDto> LoginUserAsync(LoginDto loginDto);
    }
}
