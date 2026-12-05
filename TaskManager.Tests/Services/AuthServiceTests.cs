using Moq;
using Xunit;
using TaskManager.Business.DTOs;
using TaskManager.Business.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Tests.Services
{
    /// <summary>
    /// Тесты для <see cref="AuthService"/>, проверяющие логику регистрации и входа пользователей.
    /// </summary>
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _authService = new AuthService(_userRepositoryMock.Object);
        }

        /// <summary>
        /// Проверяет, что при некорректных входных данных регистрация возвращает ошибку и не вызывает БД.
        /// </summary>
        [Theory]
        [InlineData("", "test@example.com", "Password123", "Заполните все поля.")]
        [InlineData("TestUser", "invalid-email", "Password123", "Введите корректный Email.")]
        [InlineData("TestUser", "test@example.com", "1234567", "Пароль должен содержать минимум 8 символов.")]
        public async Task RegisterWithInvalidDataReturnsError(string username, string email, string password, string expectedMessage)
        {
            var registerData = new RegisterDto { Username = username, Email = email, Password = password };

            var result = await _authService.RegisterAsync(registerData);

            Assert.False(result.Success);
            Assert.Equal(expectedMessage, result.Message);
            _userRepositoryMock.Verify(repository => repository.AddAsync(It.IsAny<User>()), Times.Never);
        }

        /// <summary>
        /// Проверяет, что регистрация с уже существующим Email возвращает ошибку.
        /// </summary>
        [Fact]
        public async Task RegisterWithExistingEmailReturnsError()
        {
            var registerData = new RegisterDto { Username = "TestUser", Email = "test@example.com", Password = "Password123" };
            _userRepositoryMock.Setup(repository => repository.ExistsByEmailAsync("test@example.com")).ReturnsAsync(true);

            var result = await _authService.RegisterAsync(registerData);

            Assert.False(result.Success);
            Assert.Equal("Пользователь с таким Email уже существует.", result.Message);
        }

        /// <summary>
        /// Проверяет, что при валидных данных создаётся пользователь с захэшированным паролем.
        /// </summary>
        [Fact]
        public async Task RegisterWithValidDataCreatesUser()
        {
            var registerData = new RegisterDto { Username = "  TestUser  ", Email = "  TEST@EXAMPLE.COM  ", Password = "Password123" };
            User? createdUser = null;

            _userRepositoryMock.Setup(repository => repository.ExistsByEmailAsync("test@example.com")).ReturnsAsync(false);
            _userRepositoryMock.Setup(repository => repository.AddAsync(It.IsAny<User>()))
                .Callback<User>(user => { user.Id = 1; createdUser = user; });

            var result = await _authService.RegisterAsync(registerData);

            Assert.True(result.Success);
            Assert.NotNull(createdUser);
            Assert.Equal("TestUser", createdUser.Username);
            Assert.Equal("test@example.com", createdUser.Email);
            Assert.True(BCrypt.Net.BCrypt.Verify("Password123", createdUser.PasswordHash));
        }

        /// <summary>
        /// Проверяет, что вход с неверным паролем или несуществующим Email возвращает ошибку.
        /// </summary>
        [Theory]
        [InlineData(null, "WrongPassword")]
        [InlineData("CorrectPassword", "WrongPassword")]
        public async Task LoginWithInvalidCredentialsReturnsError(string? correctPassword, string inputPassword)
        {
            var loginData = new LoginDto { Email = "test@example.com", Password = inputPassword };
            User? user = correctPassword == null ? null : new User { PasswordHash = BCrypt.Net.BCrypt.HashPassword(correctPassword) };

            _userRepositoryMock.Setup(repository => repository.GetByEmailAsync("test@example.com")).ReturnsAsync(user);

            var result = await _authService.LoginAsync(loginData);

            Assert.False(result.Success);
            Assert.Equal("Неверный Email или пароль.", result.Message);
        }

        /// <summary>
        /// Проверяет успешный вход при корректных учетных данных.
        /// </summary>
        [Fact]
        public async Task LoginWithValidCredentialsReturnsSuccess()
        {
            var user = new User { Id = 1, Username = "TestUser", Email = "test@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123") };
            var loginData = new LoginDto { Email = "  TEST@EXAMPLE.COM  ", Password = "Password123" };

            _userRepositoryMock.Setup(repository => repository.GetByEmailAsync("test@example.com")).ReturnsAsync(user);

            var result = await _authService.LoginAsync(loginData);

            Assert.True(result.Success);
            Assert.Equal(user.Id, result.UserId);
            Assert.Equal(user.Username, result.Username);
        }
    }
}