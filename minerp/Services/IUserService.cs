using MiniERP.DTO;

namespace MiniERP.Services;

public interface IUserService
{
    Task<string> RegisterAsync(RegisterDto dto, CancellationToken ct);
    Task<string> LoginAsync(LoginDto dto, CancellationToken ct);
}
