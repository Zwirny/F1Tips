using F1Tips.Shared.Dto;

namespace F1Tips.Web.Serivces.Abstract;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterDto registerModel);
    Task<AuthResponse?> LoginAsync(LoginDto registerModel);
}
