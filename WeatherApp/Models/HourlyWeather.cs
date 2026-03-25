using Newtonsoft.Json;

namespace WeatherApp.Models
{
    public class HourlyWeather
    {
        [JsonProperty("time")]
        public string Time { get; set; }

        [JsonProperty("temp")]
        public double Temp { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }
    }
}