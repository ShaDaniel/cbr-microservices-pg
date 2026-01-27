using Xunit;
using Moq;
using FluentAssertions;
using CurrencyService.Application.Queries;
using CurrencyService.Application.QueryHandlers;
using CurrencyService.Domain.Entities;
using CurrencyService.Domain.Interfaces;

namespace CurrencyService.Tests.Application.QueryHandlers
{
    public class GetUserCurrencyRatesQueryHandlerTests
    {
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<ICurrencyRateRepository> _mockCurrencyRateRepository;
        private readonly GetUserCurrencyRatesQueryHandler _handler;

        public GetUserCurrencyRatesQueryHandlerTests()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockCurrencyRateRepository = new Mock<ICurrencyRateRepository>();
            _handler = new GetUserCurrencyRatesQueryHandler(_mockUserRepository.Object, _mockCurrencyRateRepository.Object);
        }

        [Fact]
        public async Task Handle_WithValidUserLogin_ShouldReturnUserCurrencyRates()
        {
            // Arrange
            var userLogin = "testuser";
            var user = new User(1, userLogin, "Test User");
            var currencyRates = new List<CurrencyRate>
            {
                new CurrencyRate(1, "USD", "US Dollar", 75.50m),
                new CurrencyRate(1, "EUR", "Euro", 82.30m)
            };

            _mockUserRepository
                .Setup(x => x.GetUserByLoginAsync(userLogin, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            _mockCurrencyRateRepository
                .Setup(x => x.GetRatesByUserIdAsync(user.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(currencyRates);

            var query = new GetUserCurrencyRatesQuery { UserLogin = userLogin };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.UserId.Should().Be(user.Id);
            result.UserLogin.Should().Be(userLogin);
            result.FullName.Should().Be("Test User");
            result.CurrencyRates.Should().HaveCount(2);
            result.CurrencyRates.First().CurrencyCode.Should().Be("USD");
            result.CurrencyRates.First().Rate.Should().Be(75.50m);

            _mockUserRepository.Verify(
                x => x.GetUserByLoginAsync(userLogin, It.IsAny<CancellationToken>()),
                Times.Once);

            _mockCurrencyRateRepository.Verify(
                x => x.GetRatesByUserIdAsync(user.Id, It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task Handle_WithNonExistentUser_ShouldReturnNull()
        {
            // Arrange
            var userLogin = "nonexistent";

            _mockUserRepository
                .Setup(x => x.GetUserByLoginAsync(userLogin, It.IsAny<CancellationToken>()))
                .ReturnsAsync((User)null);

            var query = new GetUserCurrencyRatesQuery { UserLogin = userLogin };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeNull();

            _mockUserRepository.Verify(
                x => x.GetUserByLoginAsync(userLogin, It.IsAny<CancellationToken>()),
                Times.Once);

            _mockCurrencyRateRepository.Verify(
                x => x.GetRatesByUserIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task Handle_WithEmptyUserLogin_ShouldThrowArgumentException()
        {
            // Arrange
            var query = new GetUserCurrencyRatesQuery { UserLogin = string.Empty };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _handler.Handle(query, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_WithNullUserLogin_ShouldThrowArgumentException()
        {
            // Arrange
            var query = new GetUserCurrencyRatesQuery { UserLogin = null };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _handler.Handle(query, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_WithUserHavingNoCurrencyRates_ShouldReturnEmptyRatesList()
        {
            // Arrange
            var userLogin = "testuser";
            var user = new User(1, userLogin, "Test User");

            _mockUserRepository
                .Setup(x => x.GetUserByLoginAsync(userLogin, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            _mockCurrencyRateRepository
                .Setup(x => x.GetRatesByUserIdAsync(user.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((IEnumerable<CurrencyRate>)null);

            var query = new GetUserCurrencyRatesQuery { UserLogin = userLogin };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.CurrencyRates.Should().BeEmpty();
        }
    }
}