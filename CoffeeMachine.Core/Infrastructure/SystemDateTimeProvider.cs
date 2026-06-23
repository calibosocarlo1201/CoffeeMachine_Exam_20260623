using CoffeeMachine.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeMachine.Core.Infrastructure
{
    public class SystemDateTimeProvider : IDateTimeProvider
    {
        public DateTimeOffset Now() => DateTimeOffset.Now;
    }

}
