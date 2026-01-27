using Xunit;
using FluentAssertions;
using CurrencyService.Domain.Entities;

namespace CurrencyService.Tests.Domain.Entities
{
    public class CurrencyRateTests
    {
        [Fact]
        public void CurrencyRate_Constructor_WithParameters_ShouldInitializePropertiesCorrectly()
        {
            // Arrange
            var userId = 1;
            var currencyCode = "USD";
            var currencyName = "US Dollar";
            var rate = 75.50m;

            // Act
            var currencyRate = new CurrencyRate(userId, currencyCode, currencyName, rate);

            // Assert
            currencyRate.UserId.Should().Be(userId);
            currencyRate.CurrencyCode.Should().Be(currencyCode);
            currencyRate.CurrencyName.Should().Be(currencyName);
            currencyRate.Rate.Should().Be(rate);
            currencyRate.Date.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            currencyRate.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void CurrencyRate_DefaultConstructor_ShouldCreateEmptyRate()
        {
            // Act
            var currencyRate = new CurrencyRate();

            // Assert
            currencyRate.Should().NotBeNull();
        }

        [Fact]
        public void CurrencyRate_Properties_ShouldBeSettable()
        {
            // Arrange
            var currencyRate = new CurrencyRate();

            // Act
            currencyRate.Id = 1;
            currencyRate.UserId = 1;
            currencyRate.CurrencyCode = "EUR";
            currencyRate.CurrencyName = "Euro";
            currencyRate.Rate = 82.30m;
            currencyRate.Date = DateTime.UtcNow;

            // Assert
            currencyRate.Id.Should().Be(1);
            currencyRate.UserId.Should().Be(1);
            currencyRate.CurrencyCode.Should().Be("EUR");
            currencyRate.CurrencyName.Should().Be("Euro");
            currencyRate.Rate.Should().Be(82.30m);
        }

        [Theory]
        [InlineData("USD", "US Dollar", 75.50)]
        [InlineData("EUR", "Euro", 82.30)]
        [InlineData("GBP", "British Pound", 95.20)]
        public void CurrencyRate_WithVariousRates_ShouldStoreCorrectValues(string code, string name, decimal rate)
        {
            // Act
            var currencyRate = new CurrencyRate(1, code, name, rate);

            // Assert
            currencyRate.CurrencyCode.Should().Be(code);
            currencyRate.CurrencyName.Should().Be(name);
            currencyRate.Rate.Should().Be(rate);
        }
    }
}