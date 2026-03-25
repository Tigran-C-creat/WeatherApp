using FluentAssertions;
using RichardSzalay.MockHttp;
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using WeatherApp.Services;
using Xunit;

namespace WeatherApp.Tests.Services
{
    public class WeatherServiceTests
    {

        /// <summary>
        /// Проверяет, что сервис корректно извлекает название города из валидного JSON.
        /// </summary>
        [Fact]
        public async Task GetWeatherAsync_ParsesCityCorrectly()
        {
            // Arrange
            var json = File.ReadAllText("TestData/weather_real.json");

            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When("*").Respond("application/json", json);

            var client = new HttpClient(mockHttp);
            var service = new WeatherService(client);

            // Act
            var result = await service.GetWeatherAsync();

            // Assert
            result.City.Should().Be("Москва");
        }

        /// <summary>
        /// Проверяет, что сервис корректно извлекает температуру из валидного JSON.
        /// </summary>
        [Fact]
        public async Task GetWeatherAsync_ParsesTemperatureCorrectly()
        {
            // Arrange
            var json = File.ReadAllText("TestData/weather_real.json");

            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When("*").Respond("application/json", json);

            var client = new HttpClient(mockHttp);
            var service = new WeatherService(client);

            // Act
            var result = await service.GetWeatherAsync();

            // Assert
            result.Temperature.Should().BeApproximately(11.2f, 0.001f);
        }

        /// <summary>
        /// Проверяет, что сервис корректно извлекает текстовое описание погоды.
        /// </summary>
        [Fact]
        public async Task GetWeatherAsync_ParsesDescriptionCorrectly()
        {
            // Arrange
            var json = File.ReadAllText("TestData/weather_real.json");

            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When("*").Respond("application/json", json);

            var client = new HttpClient(mockHttp);
            var service = new WeatherService(client);

            // Act
            var result = await service.GetWeatherAsync();

            // Assert
            result.Description.Should().Be("Солнечно");
        }

        /// <summary>
        /// Проверяет, что сервис корректно конвертирует скорость ветра из kph в m/s.
        /// </summary>
        [Fact]
        public async Task GetWeatherAsync_ParsesWindSpeedCorrectly()
        {
            // Arrange
            var json = File.ReadAllText("TestData/weather_real.json");

            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When("*").Respond("application/json", json);

            var client = new HttpClient(mockHttp);
            var service = new WeatherService(client);

            // Act
            var result = await service.GetWeatherAsync();

            // Assert
            result.WindSpeed.Should().BeApproximately(13.7f / 3.6f, 0.1f);
        }

        /// <summary>
        /// Проверяет, что сервис корректно извлекает список дней прогноза.
        /// </summary>
        [Fact]
        public async Task GetWeatherAsync_ParsesDailyForecastCorrectly()
        {
            // Arrange
            var json = File.ReadAllText("TestData/weather_real.json");

            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When("*").Respond("application/json", json);

            var client = new HttpClient(mockHttp);
            var service = new WeatherService(client);

            // Act
            var result = await service.GetWeatherAsync();

            // Assert
            result.Forecast.Should().HaveCount(3); // days=3
        }

        /// <summary>
        /// Проверяет, что сервис корректно извлекает 24 часа почасового прогноза.
        /// </summary>
        [Fact]
        public async Task GetWeatherAsync_ParsesHourlyForecastCorrectly()
        {
            // Arrange
            var json = File.ReadAllText("TestData/weather_real.json");

            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When("*").Respond("application/json", json);

            var client = new HttpClient(mockHttp);
            var service = new WeatherService(client);

            // Act
            var result = await service.GetWeatherAsync();

            // Assert
            result.Hourly.Should().HaveCount(24);
        }

        /// <summary>
        /// Проверяет, что WeatherService корректно парсит реальный JSON WeatherAPI:
        /// город, температуру, описание, скорость ветра, прогноз и 24 часа почасовых данных.
        /// </summary>
        [Fact]
        public async Task GetWeatherAsync_ReturnsParsedWeather_FromRealJson()
        {
            // Arrange
            var json = File.ReadAllText("TestData/weather_real.json");

            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When("*").Respond("application/json", json);

            var client = new HttpClient(mockHttp);
            var service = new WeatherService(client);

            // Act
            var result = await service.GetWeatherAsync();

            // Assert
            result.City.Should().Be("Москва");
            result.Temperature.Should().BeApproximately(11.2f, 0.001f);

            result.Description.Should().Be("Солнечно");
            result.WindSpeed.Should().BeApproximately(13.7f / 3.6f, 0.1f); // kph → m/s

            result.Forecast.Should().NotBeEmpty();
            result.Hourly.Should().HaveCount(24);
        }

        /// <summary>
        /// Проверяет, что WeatherService корректно обрабатывает ошибку API (HTTP 500)
        /// и выбрасывает контролируемое исключение.
        /// </summary>
        [Fact]
        public async Task GetWeatherAsync_ThrowsException_OnServerError()
        {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            mockHttp.When("*").Respond(System.Net.HttpStatusCode.InternalServerError);

            var client = new HttpClient(mockHttp);
            var service = new WeatherService(client);

            // Act
            Func<Task> act = () => service.GetWeatherAsync();

            // Assert
            await act.Should().ThrowAsync<HttpRequestException>();
        }

    }
}
