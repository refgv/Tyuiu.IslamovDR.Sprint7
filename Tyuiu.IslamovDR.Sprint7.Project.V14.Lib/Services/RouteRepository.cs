using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Services
{
    public class RouteRepository
    {
        private readonly List<TransportRoute> items = new List<TransportRoute>();

        public IReadOnlyList<TransportRoute> GetAll() => items.AsReadOnly();

        public void ReplaceAll(IEnumerable<TransportRoute> routes)
        {
            items.Clear();
            foreach (TransportRoute route in routes)
            {
                ValidateRoute(route);
                items.Add(route.Clone());
            }
        }

        public void Add(TransportRoute route)
        {
            ValidateRoute(route);
            items.Add(route.Clone());
        }

        public void Update(int index, TransportRoute updatedRoute)
        {
            if (index < 0 || index >= items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс маршрута вне допустимого диапазона.");
            }

            ValidateRoute(updatedRoute);
            items[index] = updatedRoute.Clone();
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс маршрута вне допустимого диапазона.");
            }

            items.RemoveAt(index);
        }

        public static void ValidateRoute(TransportRoute route)
        {
            if (route == null)
            {
                throw new ArgumentNullException(nameof(route));
            }

            if (string.IsNullOrWhiteSpace(route.TransportType))
            {
                throw new ArgumentException("Необходимо указать вид транспорта.");
            }

            if (string.IsNullOrWhiteSpace(route.RouteNumber))
            {
                throw new ArgumentException("Необходимо указать номер маршрута.");
            }

            if (string.IsNullOrWhiteSpace(route.StartStop))
            {
                throw new ArgumentException("Необходимо указать начальную остановку.");
            }

            if (string.IsNullOrWhiteSpace(route.EndStop))
            {
                throw new ArgumentException("Необходимо указать конечную остановку.");
            }

            if (route.TravelTimeMinutes <= 0)
            {
                throw new ArgumentException("Время в пути должно быть положительным числом.");
            }
        }
    }
}
