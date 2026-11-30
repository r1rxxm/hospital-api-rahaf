using HospitalApi.DTOs.Auth;

namespace HospitalApi.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginDto dto);

    Task<UserResponseDto> RegisterAsync(RegisterUserDto dto);
}