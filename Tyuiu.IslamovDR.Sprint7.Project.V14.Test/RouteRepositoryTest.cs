using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Services;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14.Test
{
    [TestClass]
    public class RouteRepositoryTest
    {
        [TestMethod]
        public void ValidAddUpdateRemove()
        {
            RouteRepository repo = new RouteRepository();
            TransportRoute route = new TransportRoute
            {
                TransportType = "Автобус",
                RouteNumber = "14",
                LaunchDate = new DateTime(2020, 5, 1),
                StartStop = "ТИУ",
                EndStop = "Вокзал",
                TravelTimeMinutes = 25,
                Note = "Студенческий"
            };

            repo.Add(route);
            Assert.HasCount(1, repo.GetAll());

            TransportRoute updated = route.Clone();
            updated.TravelTimeMinutes = 30;
            repo.Update(0, updated);
            Assert.AreEqual(30, repo.GetAll()[0].TravelTimeMinutes);

            repo.RemoveAt(0);
            Assert.IsEmpty(repo.GetAll());
        }
    }
}
