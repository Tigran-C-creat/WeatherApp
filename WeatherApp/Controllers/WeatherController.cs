using System.Threading.Tasks;
using System.Web.Http;
using WeatherApp.Services;

namespace WeatherApp.Controllers
{
    public class WeatherController : ApiController
    {
        private readonly IWeatherService _service;

        public WeatherController(IWeatherService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IHttpActionResult> Get()
        {
            try
            {
                var result = await _service.GetWeatherAsync();
                return Ok(result);
            }
            catch
            {
                return BadRequest("Не удалось получить данные о погоде");
            }
        }
    }
}
