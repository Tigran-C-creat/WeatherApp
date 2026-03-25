using FluentAssertions;
using Moq;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Hosting;
using WeatherApp.Controllers;
using WeatherApp.Models;
using WeatherApp.Services;
using Xunit;

namespace WeatherApp.Tests.Controllers
{
    public class WeatherControllerTests
    {
        /// <summary>
        /// Проверяет, что WeatherController возвращает 200 OK и данные погоды,
        /// если сервис успешно выполняет запрос.
        /// </summary>
        [Fact]
        public async Task Get_ReturnsOk_WhenServiceReturnsData()
        {
            // Arrange
            var expected = new WeatherInfo
            {
                City = "Москва",
                Temperature = 10,
                Description = "Ясно"
            };

            var serviceMock = new Mock<IWeatherService>();
            serviceMock
                .Setup(s => s.GetWeatherAsync())
                .ReturnsAsync(expected);

            var controller = new WeatherController(serviceMock.Object);

            // Настройка окружения Web API 2
            controller.Request = new HttpRequestMessage();
            controller.Request.Properties[HttpPropertyKeys.HttpConfigurationKey] = new HttpConfiguration();

            // Act
            var actionResult = await controller.Get();
            var response = await actionResult.ExecuteAsync(default);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var json = await response.Content.ReadAsStringAsync();
            var content = Newtonsoft.Json.JsonConvert.DeserializeObject<WeatherInfo>(json);

            content.Should().NotBeNull();
            content.City.Should().Be("Москва");
            content.Description.Should().Be("Ясно");
            content.Temperature.Should().Be(10);
        }

        /// <summary>
        /// Проверяет, что WeatherController возвращает BadRequest,
        /// если сервис выбрасывает исключение (например, при пустом или некорректном JSON).
        /// Контроллер не пропускает исключение наружу и формирует корректный HTTP-ответ.
        /// </summary>
        [Fact]
        public async Task Get_ReturnsBadRequest_WhenServiceThrows()
        {
            // Arrange
            var serviceMock = new Mock<IWeatherService>();
            serviceMock
                .Setup(s => s.GetWeatherAsync())
                .ThrowsAsync(new Exception("Пустой JSON"));

            var controller = new WeatherController(serviceMock.Object);

            // Настройка окружения Web API 2
            controller.Request = new HttpRequestMessage();
            controller.Request.Properties[HttpPropertyKeys.HttpConfigurationKey] = new HttpConfiguration();

            // Act
            var actionResult = await controller.Get();
            var response = await actionResult.ExecuteAsync(default);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("Не удалось получить данные о погоде");
        }
    }
}
