using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using CurrencyService.API.Controllers;
using CurrencyService.Application.Queries;
using CurrencyService.Application.DTOs;
using MediatR;
using System.Threading.Tasks;

namespace CurrencyService.Tests.API.Controllers
{
    public class CurrencyExchangeControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly CurrencyExchangeController _controller;

        public CurrencyExchangeControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new CurrencyExchangeController(_mediatorMock.Object);
        }

        [Fact]
        public async Task GetCurrencyRatesByUser_WithValidUserLogin_ShouldReturnOkResultWithData()
        {
            // Arrange
            var userLogin = "testuser";
            var currencyRatesDto = new UserCurrencyRatesDto
            {
                UserLogin = userLogin,
                FullName = "Test User",
                CurrencyRates = new List<CurrencyRateDto>
                {
                    new CurrencyRateDto { CurrencyCode = "USD", CurrencyName = "US Dollar", Rate = 75.50m },
                    new CurrencyRateDto { CurrencyCode = "EUR", CurrencyName = "Euro", Rate = 82.30m }
                }
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserCurrencyRatesQuery>(), default))
                .ReturnsAsync(currencyRatesDto);

            // Act
            var result = await _controller.GetCurrencyRatesByUser(userLogin);

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.StatusCode.Should().Be(200);
            var returnedDto = okResult.Value.Should().BeOfType<UserCurrencyRatesDto>().Subject;
            returnedDto.UserLogin.Should().Be(userLogin);
            returnedDto.CurrencyRates.Should().HaveCount(2);

            _mediatorMock.Verify(m => m.Send(It.Is<GetUserCurrencyRatesQuery>(q => q.UserLogin == userLogin), default), Times.Once);
        }

        [Fact]
        public async Task GetCurrencyRatesByUser_WithNonexistentUserLogin_ShouldReturnNotFound()
        {
            // Arrange
            var userLogin = "nonexistentuser";

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserCurrencyRatesQuery>(), default))
                .ReturnsAsync((UserCurrencyRatesDto)null);

            // Act
            var result = await _controller.GetCurrencyRatesByUser(userLogin);

            // Assert
            var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
            notFoundResult.StatusCode.Should().Be(404);
            var value = notFoundResult.Value.Should().BeOfType<dynamic>().Subject;

            _mediatorMock.Verify(m => m.Send(It.Is<GetUserCurrencyRatesQuery>(q => q.UserLogin == userLogin), default), Times.Once);
        }

        [Fact]
        public async Task GetCurrencyRatesByUser_WhenMediatorThrowsException_ShouldReturnInternalServerError()
        {
            // Arrange
            var userLogin = "testuser";
            var exceptionMessage = "Database connection error";

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserCurrencyRatesQuery>(), default))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetCurrencyRatesByUser(userLogin);

            // Assert
            var statusCodeResult = result.Should().BeOfType<ObjectResult>().Subject;
            statusCodeResult.StatusCode.Should().Be(500);
            var value = statusCodeResult.Value.Should().BeOfType<dynamic>().Subject;

            _mediatorMock.Verify(m => m.Send(It.Is<GetUserCurrencyRatesQuery>(q => q.UserLogin == userLogin), default), Times.Once);
        }

        [Fact]
        public async Task GetCurrencyRatesByUser_WithValidUserButNoCurrencyRates_ShouldReturnOkResultWithEmptyList()
        {
            // Arrange
            var userLogin = "testuser";
            var currencyRatesDto = new UserCurrencyRatesDto
            {
                UserLogin = userLogin,
                FullName = "Test User",
                CurrencyRates = new List<CurrencyRateDto>()
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserCurrencyRatesQuery>(), default))
                .ReturnsAsync(currencyRatesDto);

            // Act
            var result = await _controller.GetCurrencyRatesByUser(userLogin);

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.StatusCode.Should().Be(200);
            var returnedDto = okResult.Value.Should().BeOfType<UserCurrencyRatesDto>().Subject;
            returnedDto.CurrencyRates.Should().BeEmpty();
        }
    }
}