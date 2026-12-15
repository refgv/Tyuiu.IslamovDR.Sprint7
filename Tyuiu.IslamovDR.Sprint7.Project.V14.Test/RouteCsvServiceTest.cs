using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Services;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14.Test
{
    [TestClass]
    public class RouteCsvServiceTest
    {
        [TestMethod]
        public void ValidSaveAndLoadCsv()
        {
            RouteCsvService csvService = new RouteCsvService();
            string path = Path.Combine(Path.GetTempPath(), $"RoutesTest_{Guid.NewGuid():N}.csv");

            List<TransportRoute> source = new List<TransportRoute>
            {
                new TransportRoute
                {
                    TransportType = "Автобус",
                    RouteNumber = "14",
                    LaunchDate = new DateTime(2019, 5, 10),
                    StartStop = "Вокзал",
                    EndStop = "Тюменский мкр.",
                    TravelTimeMinutes = 42,
                    Note = "Низкопольный"
                },
                new TransportRoute
                {
                    TransportType = "Маршрутка",
                    RouteNumber = "51",
                    LaunchDate = new DateTime(2022, 9, 1),
                    StartStop = "Центр",
                    EndStop = "Аэропорт",
                    TravelTimeMinutes = 35,
                    Note = "Экспресс"
                }
            };

            try
            {
                csvService.SaveToCsv(path, source);
                Assert.IsTrue(File.Exists(path));

                List<TransportRoute> loaded = csvService.LoadFromCsv(path);
                Assert.HasCount(2, loaded);
                Assert.AreEqual("Автобус", loaded[0].TransportType);
                Assert.AreEqual("14", loaded[0].RouteNumber);
                Assert.AreEqual(new DateTime(2019, 5, 10), loaded[0].LaunchDate);
                Assert.AreEqual(42, loaded[0].TravelTimeMinutes);
                Assert.AreEqual("Экспресс", loaded[1].Note);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        [TestMethod]
        public void ValidParseCsvLineWithRussianDate()
        {
            RouteCsvService csvService = new RouteCsvService();
            TransportRoute route = csvService.ParseCsvLine("Троллейбус;7;15.03.2015;Площадь Ленина;Университет;28;Без пересадок");

            Assert.AreEqual("Троллейбус", route.TransportType);
            Assert.AreEqual("7", route.RouteNumber);
            Assert.AreEqual(new DateTime(2015, 3, 15), route.LaunchDate);
            Assert.AreEqual("Площадь Ленина", route.StartStop);
            Assert.AreEqual("Университет", route.EndStop);
            Assert.AreEqual(28, route.TravelTimeMinutes);
            Assert.AreEqual("Без пересадок", route.Note);
        }
    }
}
