using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeMachine.Core.Models
{
    public class CoffeeResponse
    {
        public string Message { get; set; } = default!;
        public string Prepared { get; set; } = default!;
    }
}
