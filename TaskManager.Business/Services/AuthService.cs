using System.Net.Mail;
using BCrypt.Net;
using TaskManager.Business.DTOs;
using TaskManager.Business.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Business.Services;

/// <summary>
/// Сервис аутентификации: регистрация и вход пользователей.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    /// <summary>Создаёт сервис, использующий указанный репозиторий пользователей.</summary>
    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <inheritdoc/>
    public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            return new AuthResultDto
            {
                Success = false,
                Message = "Заполните все поля."
            };
        }

        var username = dto.Username.Trim();
        var email = dto.Email.Trim().ToLowerInvariant();

        if (username.Length > 50)
        {
            return Fail("Имя пользователя не должно превышать 50 символов.");
        }

        if (email.Length > 150 || !IsValidEmail(email))
        {
            return Fail("Введите корректный Email.");
        }

        if (dto.Password.Length < 8)
        {
            return Fail("Пароль должен содержать минимум 8 символов.");
        }

        if (await _userRepository.ExistsByEmailAsync(email))
        {
            return Fail("Пользователь с таким Email уже существует.");
        }

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return new AuthResultDto
        {
            Success = true,
            Message = "Регистрация прошла успешно.",
            UserId = user.Id,
            Username = user.Username
        };
    }

    /// <inheritdoc/>
    public async Task<AuthResultDto> LoginAsync(LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
        {
            return Fail("Введите Email и пароль.");
        }

        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            return Fail("Неверный Email или пароль.");
        }

        return new AuthResultDto
        {
            Success = true,
            Message = "Вход выполнен успешно.",
            UserId = user.Id,
            Username = user.Username
        };
    }

    /// <summary>Проверяет, что строка является валидным email-адресом.</summary>
    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return address.Address == email;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Создаёт неуспешный результат с указанным сообщением.</summary>
    private static AuthResultDto Fail(string message)
    {
        return new AuthResultDto
        {
            Success = false,
            Message = message
        };
    }
}