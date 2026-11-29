using Autofac;
using Microsoft.AspNetCore.Mvc;
using ServiceContract;

namespace DIP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICitiesService _citiesService;
        private readonly ILifetimeScope _lifeTimeScope;

        public HomeController(ICitiesService citiesService, ILifetimeScope serviceScopeFactory)
        {
            _citiesService = citiesService;
            _lifeTimeScope = serviceScopeFactory;
        }

        [Route("/")]
        public IActionResult Index()
        {
            List<string> cities = _citiesService.GetCities();

            using (ILifetimeScope scope = _lifeTimeScope.BeginLifetimeScope()) { }

            return Content(string.Join("\n", cities));
        }
    }
}
