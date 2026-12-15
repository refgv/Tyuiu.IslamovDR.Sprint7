using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Services;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14.Test
{
    [TestClass]
    public class RouteStatisticsServiceTest
    {
        private static List<TransportRoute> CreateSampleRoutes() => new List<TransportRoute>
        {
            new TransportRoute { TransportType = "Автобус", RouteNumber = "1", TravelTimeMinutes = 20 },
            new TransportRoute { TransportType = "Автобус", RouteNumber = "2", TravelTimeMinutes = 40 },
            new TransportRoute { TransportType = "Трамвай", RouteNumber = "3", TravelTimeMinutes = 30 }
        };

        [TestMethod]
        public void ValidGetRouteCount()
        {
            RouteStatisticsService stats = new RouteStatisticsService();
            Assert.AreEqual(3, stats.GetRouteCount(CreateSampleRoutes()));
        }

        [TestMethod]
        public void ValidGetTotalTravelTime()
        {
            RouteStatisticsService stats = new RouteStatisticsService();
            Assert.AreEqual(90, stats.GetTotalTravelTime(CreateSampleRoutes()));
        }

        [TestMethod]
        public void ValidGetAverageTravelTime()
        {
            RouteStatisticsService stats = new RouteStatisticsService();
            Assert.AreEqual(30.0, stats.GetAverageTravelTime(CreateSampleRoutes()));
        }

        [TestMethod]
        public void ValidGetMinTravelTime()
        {
            RouteStatisticsService stats = new RouteStatisticsService();
            Assert.AreEqual(20, stats.GetMinTravelTime(CreateSampleRoutes()));
        }

        [TestMethod]
        public void ValidGetMaxTravelTime()
        {
            RouteStatisticsService stats = new RouteStatisticsService();
            Assert.AreEqual(40, stats.GetMaxTravelTime(CreateSampleRoutes()));
        }

        [TestMethod]
        public void ValidGetCountByTransportType()
        {
            RouteStatisticsService stats = new RouteStatisticsService();
            Dictionary<string, int> counts = stats.GetCountByTransportType(CreateSampleRoutes());
            Assert.AreEqual(2, counts["Автобус"]);
            Assert.AreEqual(1, counts["Трамвай"]);
        }

        [TestMethod]
        public void ValidGetAverageTravelTimeByTransportType()
        {
            RouteStatisticsService stats = new RouteStatisticsService();
            Dictionary<string, double> averages = stats.GetAverageTravelTimeByTransportType(CreateSampleRoutes());
            Assert.AreEqual(30.0, averages["Автобус"]);
            Assert.AreEqual(30.0, averages["Трамвай"]);
        }
    }
}
