using Newtonsoft.Json;

namespace WeatherApp.Models
{
    public class DailyForecast
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("minTemp")]
        public double MinTemp { get; set; }

        [JsonProperty("maxTemp")]
        public double MaxTemp { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}