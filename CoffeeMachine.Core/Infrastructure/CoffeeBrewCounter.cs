using CoffeeMachine.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeMachine.Core.Infrastructure
{
    public class CoffeeBrewCounter : ICoffeeBrewCounter
    {
        private int _count = 0;
        private readonly object _lock = new();

        public int IncrementAndGet()
        {
            lock (_lock)
            {
                _count++;
                return _count;
            }
        }
    }

}
