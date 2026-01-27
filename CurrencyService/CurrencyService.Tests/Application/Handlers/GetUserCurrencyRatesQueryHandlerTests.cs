using Xunit;
using Moq;
using FluentAssertions;
using CurrencyService.Application.Queries;
using CurrencyService.Application.Handlers;
using CurrencyService.Application.DTOs;
using CurrencyService.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace CurrencyService.Tests.Application.Handlers
{
    public class GetUserCurrencyRatesQueryHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<ICurrencyRateRepository> _currencyRateRepositoryMock;
        private readonly GetUserCurrencyRatesQueryHandler _handler;

        public GetUserCurrencyRatesQueryHandlerTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _currencyRateRepositoryMock = new Mock<ICurrencyRateRepository>();
            _handler = new GetUserCurrencyRatesQueryHandler(_userRepositoryMock.Object, _currencyRateRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_WithValidUserLogin_ShouldReturnUserCurrencyRates()
        {
            // Arrange
            var userLogin = "testuser";
            var userId = 1;
            var query = new GetUserCurrencyRatesQuery { UserLogin = userLogin };

            var user = new Domain.Entities.User(userId, userLogin, "Test User");
            var currencyRates = new List<Domain.Entities.CurrencyRate>
            {
                new Domain.Entities.CurrencyRate(userId, "USD", "US Dollar", 75.50m),
                new Domain.Entities.CurrencyRate(userId, "EUR", "Euro", 82.30m)
            };

            _userRepositoryMock.Setup(r => r.GetByLoginAsync(userLogin, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            _currencyRateRepositoryMock.Setup(r => r.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(currencyRates);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.UserLogin.Should().Be(userLogin);
            result.FullName.Should().Be("Test User");
            result.CurrencyRates.Should().HaveCount(2);
            result.CurrencyRates.First().CurrencyCode.Should().Be("USD");
            result.CurrencyRates.Last().CurrencyCode.Should().Be("EUR");

            _userRepositoryMock.Verify(r => r.GetByLoginAsync(userLogin, It.IsAny<CancellationToken>()), Times.Once);
            _currencyRateRepositoryMock.Verify(r => r.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_WithInvalidUserLogin_ShouldReturnNull()
        {
            // Arrange
            var userLogin = "nonexistentuser";
            var query = new GetUserCurrencyRatesQuery { UserLogin = userLogin };

            _userRepositoryMock.Setup(r => r.GetByLoginAsync(userLogin, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Domain.Entities.User)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeNull();
            _userRepositoryMock.Verify(r => r.GetByLoginAsync(userLogin, It.IsAny<CancellationToken>()), Times.Once);
            _currencyRateRepositoryMock.Verify(r => r.GetByUserIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_WithValidUserButNoCurrencyRates_ShouldReturnEmptyRatesList()
        {
            // Arrange
            var userLogin = "testuser";
            var userId = 1;
            var query = new GetUserCurrencyRatesQuery { UserLogin = userLogin };

            var user = new Domain.Entities.User(userId, userLogin, "Test User");
            var emptyRates = new List<Domain.Entities.CurrencyRate>();

            _userRepositoryMock.Setup(r => r.GetByLoginAsync(userLogin, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            _currencyRateRepositoryMock.Setup(r => r.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(emptyRates);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.UserLogin.Should().Be(userLogin);
            result.CurrencyRates.Should().BeEmpty();
        }
    }
}