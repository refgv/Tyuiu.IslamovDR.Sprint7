using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Interfaces;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Services
{
    public class RouteStatisticsService : IRouteStatisticsService
    {
        public int GetRouteCount(IEnumerable<TransportRoute> routes)
        {
            return routes.Count();
        }

        public int GetTotalTravelTime(IEnumerable<TransportRoute> routes)
        {
            return routes.Sum(r => r.TravelTimeMinutes);
        }

        public double GetAverageTravelTime(IEnumerable<TransportRoute> routes)
        {
            List<TransportRoute> list = routes.ToList();
            if (list.Count == 0)
            {
                return 0;
            }

            return Math.Round(list.Average(r => r.TravelTimeMinutes), 2);
        }

        public int GetMinTravelTime(IEnumerable<TransportRoute> routes)
        {
            List<TransportRoute> list = routes.ToList();
            if (list.Count == 0)
            {
                return 0;
            }

            return list.Min(r => r.TravelTimeMinutes);
        }

        public int GetMaxTravelTime(IEnumerable<TransportRoute> routes)
        {
            List<TransportRoute> list = routes.ToList();
            if (list.Count == 0)
            {
                return 0;
            }

            return list.Max(r => r.TravelTimeMinutes);
        }

        public Dictionary<string, int> GetCountByTransportType(IEnumerable<TransportRoute> routes)
        {
            return routes
                .GroupBy(r => string.IsNullOrWhiteSpace(r.TransportType) ? "Не указан" : r.TransportType)
                .OrderBy(g => g.Key, StringComparer.CurrentCultureIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, double> GetAverageTravelTimeByTransportType(IEnumerable<TransportRoute> routes)
        {
            return routes
                .GroupBy(r => string.IsNullOrWhiteSpace(r.TransportType) ? "Не указан" : r.TransportType)
                .OrderBy(g => g.Key, StringComparer.CurrentCultureIgnoreCase)
                .ToDictionary(g => g.Key, g => Math.Round(g.Average(r => r.TravelTimeMinutes), 2));
        }
    }
}
