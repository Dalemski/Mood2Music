using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessLayer.Services;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Identity;
using Moq;
using Xunit;

namespace Tests.BusinessLayer.Services
{
    public class UserServiceTests
    {
        private readonly Mock<UserRepository> _mockUserRepository;
        private readonly Mock<IPasswordHasher<User>> _mockPasswordHasher;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _mockUserRepository = new Mock<UserRepository>();
            _mockPasswordHasher = new Mock<IPasswordHasher<User>>();
            _userService = new UserService(_mockUserRepository.Object, _mockPasswordHasher.Object);
        }

        [Fact]
        public async Task IsEmailInUseAsync_ShouldReturnTrue_WhenEmailExists()
        {
            // Arrange
            var email = "test@example.com";
            _mockUserRepository.Setup(repo => repo.IsEmailInUseAsync(email)).ReturnsAsync(true);

            // Act
            var result = await _userService.IsEmailInUseAsync(email);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsEmailInUseAsync_ShouldReturnFalse_WhenEmailDoesNotExist()
        {
            // Arrange
            var email = "nonexistent@example.com";
            _mockUserRepository.Setup(repo => repo.IsEmailInUseAsync(email)).ReturnsAsync(false);

            // Act
            var result = await _userService.IsEmailInUseAsync(email);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task GetProfilePictureUrlAsync_ShouldReturnProfilePictureUrl_WhenUserExists()
        {
            // Arrange
            var accountId = 1;
            var expectedUrl = "https://example.com/avatar.png";
            var user = new User { AccountId = accountId, ProfilePictureUrl = expectedUrl };

            _mockUserRepository.Setup(repo => repo.GetUserByIdAsync(accountId)).ReturnsAsync(user);

            // Act
            var result = await _userService.GetProfilePictureUrlAsync(accountId);

            // Assert
            Assert.Equal(expectedUrl, result);
        }
    }
}

        