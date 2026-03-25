using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly string _apiKey;
        private readonly HttpClient _client;

        public WeatherService(HttpClient client)
        {
            _client = client;
            _apiKey = System.Configuration.ConfigurationManager.AppSettings["WeatherApiKey"];
        }

        public async Task<WeatherInfo> GetWeatherAsync()
        {
            var json = await LoadWeatherJsonAsync("55.7558", "37.6173");

            var info = ParseCurrentWeather(json);

            ParseHourlyForecast(json, info);
            ParseDailyForecast(json, info);

            return info;
        }

        private async Task<JObject> LoadWeatherJsonAsync(string lat, string lon)
        {
            var url = $"http://api.weatherapi.com/v1/forecast.json?key={_apiKey}&q={lat},{lon}&days=3&lang=ru";
            var response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode(); 

            var json = await response.Content.ReadAsStringAsync();
            return JObject.Parse(json);
        }

        private WeatherInfo ParseCurrentWeather(JObject json)
        {
            return new WeatherInfo
            {
                City = json["location"]["name"].ToString(),
                Temperature = (double)json["current"]["temp_c"],
                Description = json["current"]["condition"]["text"].ToString(),
                WindSpeed = (double)json["current"]["wind_kph"] / 3.6,
                Hourly = new List<HourlyWeather>(),
                Forecast = new List<DailyForecast>()
            };
        }

        private void ParseHourlyForecast(JObject json, WeatherInfo info)
        {
            var now = DateTime.Now;
            var forecastDays = json["forecast"]["forecastday"];
            int hoursAdded = 0;

            foreach (var day in forecastDays)
            {
                foreach (var h in day["hour"])
                {
                    var hourTime = DateTime.Parse(h["time"].ToString());

                    if (hourTime > now && hoursAdded < 24)
                    {
                        info.Hourly.Add(new HourlyWeather
                        {
                            Time = hourTime.ToString("HH:mm"),
                            Temp = (double)h["temp_c"],
                            Icon = h["condition"]["icon"].ToString()
                        });

                        hoursAdded++;
                    }
                }

                if (hoursAdded >= 24) break;
            }
        }

        private void ParseDailyForecast(JObject json, WeatherInfo info)
        {
            var forecastDays = json["forecast"]["forecastday"];

            foreach (var d in forecastDays)
            {
                info.Forecast.Add(new DailyForecast
                {
                    Date = DateTime.Parse(d["date"].ToString()).ToString("dd.MM"),
                    MinTemp = (double)d["day"]["mintemp_c"],
                    MaxTemp = (double)d["day"]["maxtemp_c"],
                    Icon = d["day"]["condition"]["icon"].ToString(),
                    Description = d["day"]["condition"]["text"].ToString()
                });
            }
        }
    }
}
