using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TaskManagerApi.Configuration;
using TaskManagerApi.Data;
using TaskManagerApi.Models.DTOs.Requests;
using TaskManagerApi.Models.DTOs.Responses;
using TaskManagerApi.Models.Exceptions;
using TaskManagerApi.Services.Interfaces;

namespace TaskManagerApi.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        ApplicationDbContext context,
        IJwtTokenService jwtTokenService,
        IOptions<JwtSettings> jwtSettings,
        ILogger<AuthService> logger)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email || u.Username == request.Username);

        if (existingUser != null)
        {
            if (existingUser.Email == request.Email)
                throw new ValidationException("Email already exists");
            
            throw new ValidationException("Username already exists");
        }
        
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, 12);
    
        var user = new Models.Entities.User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User {Username} registered successfully", user.Username);

        var token = _jwtTokenService.GenerateToken(user.Id, user.Email, user.Username);

        return new AuthResponse
        {
            Token = token,
            ExpiresIn = _jwtSettings.ExpirationInMinutes * 60,
            User = MapToUserResponse(user)
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);

        if (user == null)
        {
            _logger.LogWarning("Login attempt failed: User not found with email {Email}", request.Email);
            throw new UnauthorizedException("Invalid email or password");
        }

        var isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (!isPasswordValid)
        {
            _logger.LogWarning("Login attempt failed: Invalid password for user {Username}", user.Username);
            throw new UnauthorizedException("Invalid email or password");
        }

        _logger.LogInformation("User {Username} logged in successfully", user.Username);

        var token = _jwtTokenService.GenerateToken(user.Id, user.Email, user.Username);

        return new AuthResponse
        {
            Token = token,
            ExpiresIn = _jwtSettings.ExpirationInMinutes * 60,
            User = MapToUserResponse(user)
        };
    }

    public async Task<UserResponse> GetUserByIdAsync(Guid userId)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

        if (user == null)
        {
            throw new NotFoundException($"User with ID {userId} not found");
        }

        return MapToUserResponse(user);
    }

    private static UserResponse MapToUserResponse(Models.Entities.User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            CreatedAt = user.CreatedAt
        };
    }
}
