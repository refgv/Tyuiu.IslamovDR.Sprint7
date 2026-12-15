using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Interfaces;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Services
{
    public class RouteQueryService : IRouteQueryService
    {
        public List<TransportRoute> Search(IEnumerable<TransportRoute> routes, string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return routes.ToList();
            }

            string q = query.Trim();
            return routes.Where(r =>
                r.TransportType.Contains(q, StringComparison.OrdinalIgnoreCase)
                || r.RouteNumber.Contains(q, StringComparison.OrdinalIgnoreCase)
                || r.StartStop.Contains(q, StringComparison.OrdinalIgnoreCase)
                || r.EndStop.Contains(q, StringComparison.OrdinalIgnoreCase)
                || r.Note.Contains(q, StringComparison.OrdinalIgnoreCase)
                || r.LaunchDate.ToString("dd.MM.yyyy").Contains(q, StringComparison.OrdinalIgnoreCase)
                || r.TravelTimeMinutes.ToString().Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<TransportRoute> FilterByTransportType(IEnumerable<TransportRoute> routes, string transportType)
        {
            if (string.IsNullOrWhiteSpace(transportType)
                || transportType.Equals("Все", StringComparison.OrdinalIgnoreCase))
            {
                return routes.ToList();
            }

            return routes
                .Where(r => r.TransportType.Equals(transportType.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<TransportRoute> FilterByDateRange(IEnumerable<TransportRoute> routes, DateTime startDate, DateTime endDate)
        {
            DateTime from = startDate.Date;
            DateTime to = endDate.Date;
            if (from > to)
            {
                (from, to) = (to, from);
            }

            return routes
                .Where(r => r.LaunchDate.Date >= from && r.LaunchDate.Date <= to)
                .ToList();
        }

        public List<TransportRoute> FilterByTravelTimeRange(IEnumerable<TransportRoute> routes, int minMinutes, int maxMinutes)
        {
            int min = Math.Min(minMinutes, maxMinutes);
            int max = Math.Max(minMinutes, maxMinutes);

            return routes
                .Where(r => r.TravelTimeMinutes >= min && r.TravelTimeMinutes <= max)
                .ToList();
        }

        public List<TransportRoute> SortByField(IEnumerable<TransportRoute> routes, RouteSortField field, bool ascending)
        {
            return field switch
            {
                RouteSortField.RouteNumber => ascending
                    ? routes.OrderBy(r => ExtractLeadingNumber(r.RouteNumber)).ThenBy(r => r.RouteNumber, StringComparer.OrdinalIgnoreCase).ToList()
                    : routes.OrderByDescending(r => ExtractLeadingNumber(r.RouteNumber)).ThenByDescending(r => r.RouteNumber, StringComparer.OrdinalIgnoreCase).ToList(),
                RouteSortField.TransportType => ascending
                    ? routes.OrderBy(r => r.TransportType, StringComparer.CurrentCultureIgnoreCase).ToList()
                    : routes.OrderByDescending(r => r.TransportType, StringComparer.CurrentCultureIgnoreCase).ToList(),
                RouteSortField.LaunchDate => ascending
                    ? routes.OrderBy(r => r.LaunchDate).ToList()
                    : routes.OrderByDescending(r => r.LaunchDate).ToList(),
                RouteSortField.StartStop => ascending
                    ? routes.OrderBy(r => r.StartStop, StringComparer.CurrentCultureIgnoreCase).ToList()
                    : routes.OrderByDescending(r => r.StartStop, StringComparer.CurrentCultureIgnoreCase).ToList(),
                RouteSortField.EndStop => ascending
                    ? routes.OrderBy(r => r.EndStop, StringComparer.CurrentCultureIgnoreCase).ToList()
                    : routes.OrderByDescending(r => r.EndStop, StringComparer.CurrentCultureIgnoreCase).ToList(),
                RouteSortField.TravelTimeMinutes => ascending
                    ? routes.OrderBy(r => r.TravelTimeMinutes).ToList()
                    : routes.OrderByDescending(r => r.TravelTimeMinutes).ToList(),
                _ => routes.ToList()
            };
        }

        private static int ExtractLeadingNumber(string routeNumber)
        {
            string digits = new string(routeNumber.TakeWhile(char.IsDigit).ToArray());
            return int.TryParse(digits, out int num) ? num : int.MaxValue;
        }
    }
}
