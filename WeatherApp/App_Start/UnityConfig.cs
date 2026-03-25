using System.Net.Http;
using System.Web.Http;
using Unity;
using Unity.WebApi;
using WeatherApp.Services;

namespace WeatherApp
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();

            container.RegisterSingleton<HttpClient>();

            container.RegisterType<IWeatherService, WeatherService>();

            GlobalConfiguration.Configuration.DependencyResolver =
                new UnityDependencyResolver(container);
        }
    }
}