using CoffeeMachine.Core.Interface;
using CoffeeMachine.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeMachine.Core.Services
{
    public class CoffeeService
    {
        private readonly ICoffeeBrewCounter _counter;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CoffeeService(
            ICoffeeBrewCounter counter,
            IDateTimeProvider dateTimeProvider)
        {
            _counter = counter;
            _dateTimeProvider = dateTimeProvider;
        }

        public (int StatusCode, CoffeeResponse? Response) BrewCoffee()
        {
            var now = _dateTimeProvider.Now();

            if (now.Month == 4 && now.Day == 1)
                return (418, null);

            var count = _counter.IncrementAndGet();

            Console.WriteLine($"count: {count}");

            if (count % 5 == 0)
                return (503, null);

            var response = new CoffeeResponse
            {
                Message = "Your piping hot coffee is ready",
                Prepared = now.ToString("yyyy-MM-ddTHH:mm:sszzz")
            };

            return (200, response);
        }
    }

}
