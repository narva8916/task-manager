using System.Security.Claims;

namespace TaskManagerApi.Services.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string email, string username);
    ClaimsPrincipal? ValidateToken(string token);
}
