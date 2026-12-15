using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Services;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14.Test
{
    [TestClass]
    public class RouteQueryServiceTest
    {
        private static List<TransportRoute> CreateSampleRoutes() => new List<TransportRoute>
        {
            new TransportRoute { TransportType = "Автобус", RouteNumber = "25", LaunchDate = new DateTime(2018, 4, 12), StartStop = "Вокзал", EndStop = "Лесобаза", TravelTimeMinutes = 48, Note = "Низкопольный" },
            new TransportRoute { TransportType = "Маршрутка", RouteNumber = "6", LaunchDate = new DateTime(2021, 7, 20), StartStop = "Центр", EndStop = "ТЦ Кристалл", TravelTimeMinutes = 25, Note = "Экспресс" },
            new TransportRoute { TransportType = "Электробус", RouteNumber = "10", LaunchDate = new DateTime(2024, 2, 1), StartStop = "Аэропорт", EndStop = "Центр", TravelTimeMinutes = 35, Note = "Экологичный" }
        };

        [TestMethod]
        public void ValidSearch()
        {
            RouteQueryService service = new RouteQueryService();
            List<TransportRoute> res = service.Search(CreateSampleRoutes(), "экспресс");
            Assert.HasCount(1, res);
            Assert.AreEqual("6", res[0].RouteNumber);
        }

        [TestMethod]
        public void ValidFilterByTransportType()
        {
            RouteQueryService service = new RouteQueryService();
            List<TransportRoute> res = service.FilterByTransportType(CreateSampleRoutes(), "Автобус");
            Assert.HasCount(1, res);
            Assert.AreEqual("25", res[0].RouteNumber);
        }

        [TestMethod]
        public void ValidFilterByDateRange()
        {
            RouteQueryService service = new RouteQueryService();
            List<TransportRoute> res = service.FilterByDateRange(CreateSampleRoutes(), new DateTime(2020, 1, 1), new DateTime(2025, 1, 1));
            Assert.HasCount(2, res);
        }

        [TestMethod]
        public void ValidFilterByTravelTimeRange()
        {
            RouteQueryService service = new RouteQueryService();
            List<TransportRoute> res = service.FilterByTravelTimeRange(CreateSampleRoutes(), 30, 50);
            Assert.HasCount(2, res);
        }

        [TestMethod]
        public void ValidSortByTravelTimeDescending()
        {
            RouteQueryService service = new RouteQueryService();
            List<TransportRoute> res = service.SortByField(CreateSampleRoutes(), RouteSortField.TravelTimeMinutes, false);
            Assert.AreEqual(48, res[0].TravelTimeMinutes);
            Assert.AreEqual(35, res[1].TravelTimeMinutes);
            Assert.AreEqual(25, res[2].TravelTimeMinutes);
        }

        [TestMethod]
        public void ValidSortByRouteNumberNumericOrder()
        {
            RouteQueryService service = new RouteQueryService();
            List<TransportRoute> res = service.SortByField(CreateSampleRoutes(), RouteSortField.RouteNumber, true);
            Assert.AreEqual("6", res[0].RouteNumber);
            Assert.AreEqual("10", res[1].RouteNumber);
            Assert.AreEqual("25", res[2].RouteNumber);
        }
    }
}
