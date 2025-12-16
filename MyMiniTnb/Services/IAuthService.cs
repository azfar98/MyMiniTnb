using MyMiniTnb.Models;

namespace MyMiniTnb.Services;

public interface IAuthService
{
    Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request);
    Task LogoutAsync();
    Task<string?> GetTokenAsync();
    Task<bool> IsLoggedInAsync();
}
