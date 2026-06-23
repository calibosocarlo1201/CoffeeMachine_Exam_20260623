using CoffeeMachine.Core.Services;
using CoffeeMachine.Core.Interface;
using FluentAssertions;
using Moq;
using Xunit;

namespace CoffeeMachine.Test.Services
{
    public class CoffeeServiceTests
    {
        [Fact]
        public void BrewCoffee_Returns200_WhenNormalDay()
        {
            // Arrange
            var dateMock = new Mock<IDateTimeProvider>();
            dateMock.Setup(x => x.Now())
                .Returns(new DateTimeOffset(2026, 2, 1, 10, 0, 0, TimeSpan.Zero));

            var counterMock = new Mock<ICoffeeBrewCounter>();
            counterMock.Setup(x => x.IncrementAndGet()).Returns(1);

            var service = new CoffeeService(counterMock.Object, dateMock.Object);

            // Act
            var result = service.BrewCoffee();

            // Assert
            result.StatusCode.Should().Be(200);
            result.Response.Should().NotBeNull();
            result.Response!.Message.Should().Be("Your piping hot coffee is ready");
        }

        [Fact]
        public void BrewCoffee_Returns418_OnAprilFirst()
        {
            var dateMock = new Mock<IDateTimeProvider>();
            dateMock.Setup(x => x.Now())
                .Returns(new DateTimeOffset(2026, 4, 1, 10, 0, 0, TimeSpan.Zero));

            var counterMock = new Mock<ICoffeeBrewCounter>();

            var service = new CoffeeService(counterMock.Object, dateMock.Object);

            var result = service.BrewCoffee();

            result.StatusCode.Should().Be(418);
            result.Response.Should().BeNull();
        }

        [Fact]
        public void BrewCoffee_Returns503_OnFifthCall()
        {
            var dateMock = new Mock<IDateTimeProvider>();
            dateMock.Setup(x => x.Now()).Returns(DateTimeOffset.Now);

            var counterMock = new Mock<ICoffeeBrewCounter>();
            counterMock.Setup(x => x.IncrementAndGet()).Returns(5);

            var service = new CoffeeService(counterMock.Object, dateMock.Object);

            var result = service.BrewCoffee();

            result.StatusCode.Should().Be(503);
        }

        [Fact]
        public void BrewCoffee_FormatsDate_AsIso8601()
        {
            var fixedDate = new DateTimeOffset(2026, 2, 1, 10, 0, 0, TimeSpan.Zero);

            var dateMock = new Mock<IDateTimeProvider>();
            dateMock.Setup(x => x.Now()).Returns(fixedDate);

            var counterMock = new Mock<ICoffeeBrewCounter>();
            counterMock.Setup(x => x.IncrementAndGet()).Returns(1);

            var service = new CoffeeService(counterMock.Object, dateMock.Object);

            var result = service.BrewCoffee();

            result.Response!.Prepared
                .Should().Be("2026-02-01T10:00:00+00:00");
        }
    }
}
