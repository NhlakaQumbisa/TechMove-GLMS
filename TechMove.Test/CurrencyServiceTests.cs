using TechMove.Web.Services;

namespace TechMove.Tests
{
    public class CurrencyServiceTests
    {
        private readonly CurrencyService _service;

        public CurrencyServiceTests()
        {
            _service = new CurrencyService(null!, null!);
        }

        [Fact]
        public void ConvertUsdToZar_CorrectCalculation()
        {
            // Arrange
            decimal usdAmount = 100m;
            decimal rate = 18.50m;

            // Act
            decimal result = _service.ConvertUsdToZar(usdAmount, rate);

            // Assert
            Assert.Equal(1850.00m, result);
        }

        [Fact]
        public void ConvertUsdToZar_ZeroAmount_ReturnsZero()
        {
            decimal result = _service.ConvertUsdToZar(0m, 18.50m);
            Assert.Equal(0m, result);
        }

        [Fact]
        public void ConvertUsdToZar_RoundsToTwoDecimalPlaces()
        {
            decimal result = _service.ConvertUsdToZar(1m, 18.555m);
            Assert.Equal(18.56m, result);
        }
    }
}