using Newtonsoft.Json;
using System.Collections.Generic;

namespace WeatherApp.Models
{
    public class WeatherInfo
    {
        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("temperature")]
        public double Temperature { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("windSpeed")]
        public double WindSpeed { get; set; }


        [JsonProperty("hourly")]
        public List<HourlyWeather> Hourly { get; set; }

        [JsonProperty("forecast")]
        public List<DailyForecast> Forecast { get; set; }
    }
}