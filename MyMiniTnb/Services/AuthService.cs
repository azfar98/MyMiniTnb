using MyMiniTnb.Models;
using Microsoft.Maui.Storage;

namespace MyMiniTnb.Services;

public class AuthService : IAuthService
{
    private const string TokenKey = "auth_token";
    private const string UserKey = "auth_user";

    public async Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request)
    {
        // MOCK LOGIN (later replace with real API call)
        if (request.Email.Equals("demo@user.com", StringComparison.OrdinalIgnoreCase) && request.Password == "1234")
        {
            var fakeJwt = "fake.jwt.token." + Guid.NewGuid().ToString("N");
            var resp = new LoginResponse(fakeJwt, "Demo User");

            await SecureStorage.SetAsync(TokenKey, resp.Token);
            await SecureStorage.SetAsync(UserKey, resp.UserName);

            return ApiResult<LoginResponse>.Ok(resp);
        }

        return ApiResult<LoginResponse>.Fail("Invalid credentials.");
    }

    public Task LogoutAsync()
    {
        SecureStorage.Remove(TokenKey);
        SecureStorage.Remove(UserKey);
        return Task.CompletedTask;
    }

    public async Task<string?> GetTokenAsync()
    {
        return await SecureStorage.GetAsync(TokenKey);
    }

    public async Task<bool> IsLoggedInAsync()
    {
        var token = await GetTokenAsync();
        return !string.IsNullOrWhiteSpace(token);
    }
}
