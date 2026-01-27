using Xunit;
using FluentAssertions;
using CurrencyService.Domain.Entities;

namespace CurrencyService.Tests.Domain.Entities
{
    public class UserTests
    {
        [Fact]
        public void User_Constructor_WithParameters_ShouldInitializePropertiesCorrectly()
        {
            // Arrange
            var id = 1;
            var login = "testuser";
            var fullName = "Test User";

            // Act
            var user = new User(id, login, fullName);

            // Assert
            user.Id.Should().Be(id);
            user.Login.Should().Be(login);
            user.FullName.Should().Be(fullName);
            user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            user.IsActive.Should().BeTrue();
        }

        [Fact]
        public void User_DefaultConstructor_ShouldCreateEmptyUser()
        {
            // Act
            var user = new User();

            // Assert
            user.Should().NotBeNull();
        }

        [Fact]
        public void User_Properties_ShouldBeSettable()
        {
            // Arrange
            var user = new User();

            // Act
            user.Id = 1;
            user.Login = "testuser";
            user.FullName = "Test User";
            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;

            // Assert
            user.Id.Should().Be(1);
            user.Login.Should().Be("testuser");
            user.FullName.Should().Be("Test User");
            user.IsActive.Should().BeFalse();
            user.UpdatedAt.Should().NotBeNull();
        }
    }
}