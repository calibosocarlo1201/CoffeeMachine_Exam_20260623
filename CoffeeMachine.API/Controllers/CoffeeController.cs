using CoffeeMachine.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeMachine.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoffeeController : ControllerBase
    {
        private readonly CoffeeService _coffeeService;

        public CoffeeController(CoffeeService coffeeService)
        {
            _coffeeService = coffeeService;
        }

        [HttpGet("/brew-coffee")]
        public IActionResult BrewCoffee()
        {
            var result = _coffeeService.BrewCoffee();

            if (result.Response == null)
                return StatusCode(result.StatusCode);

            return StatusCode(result.StatusCode, result.Response);
        }
    }
}
