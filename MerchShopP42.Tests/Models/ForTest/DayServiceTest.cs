using MerchShopP42.Models.ForTest;

namespace MerchShopP42.Tests.Models.ForTest
{
    internal class MockSystemClock : ISystemClock
    {
        private readonly DateTime _mockTime;
        public MockSystemClock(DateTime mockTime)
        {
            _mockTime = mockTime;
        }
        public DateTime GetCurrentTime => _mockTime;
    }

    public class DayServiceTest
    {
        [Fact]
        public void GetDayTime_ReturnsCorrectGreeting()
        {
            var values = new[] {
                new { MockTime = new DateTime(2024, 6, 1, 7, 0, 0), ExpectedGreeting = "Добрий ранок" },
                new { MockTime = new DateTime(2024, 6, 1, 13, 0, 0), ExpectedGreeting = "Добрий день" },
                new { MockTime = new DateTime(2024, 6, 1, 13, 59, 0), ExpectedGreeting = "Добрий день" },
                new { MockTime = new DateTime(2024, 6, 1, 19, 0, 0), ExpectedGreeting = "Добрий вечір" },
                new { MockTime = new DateTime(2024, 6, 1, 23, 0, 0), ExpectedGreeting = "Доброї ночі" }
            };

            foreach (var value in values)
            {
                var systemClock = new MockSystemClock(value.MockTime);
                var dayService = new DayService(systemClock);

                Assert.Equal(value.ExpectedGreeting, dayService.GetGreeting());
            }
        }
    }
}
