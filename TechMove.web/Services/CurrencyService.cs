using System.Text.Json;

namespace TechMove.Web.Services
{
    public interface ICurrencyService
    {
        Task<decimal> GetUsdToZarRateAsync();
        decimal ConvertUsdToZar(decimal usdAmount, decimal rate);
    }

    public class CurrencyService : ICurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public CurrencyService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<decimal> GetUsdToZarRateAsync()
        {
            try
            {
                var apiKey = _config["CurrencyApi:ApiKey"];
                var url = $"https://v6.exchangerate-api.com/v6/{apiKey}/latest/USD";

                var response = await _httpClient.GetStringAsync(url);
                var json = JsonDocument.Parse(response);
                var rate = json.RootElement
                    .GetProperty("conversion_rates")
                    .GetProperty("ZAR")
                    .GetDecimal();

                return rate;
            }
            catch
            {
                // Fallback rate if API is down
                return 18.50m;
            }
        }

        public decimal ConvertUsdToZar(decimal usdAmount, decimal rate)
        {
            return Math.Round(usdAmount * rate, 2);
        }
    }
}