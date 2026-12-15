using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Interfaces
{
    public interface IRouteCsvService
    {
        List<TransportRoute> LoadFromCsv(string filePath);
        void SaveToCsv(string filePath, IEnumerable<TransportRoute> routes);
    }

    public interface IRouteQueryService
    {
        List<TransportRoute> Search(IEnumerable<TransportRoute> routes, string query);
        List<TransportRoute> FilterByTransportType(IEnumerable<TransportRoute> routes, string transportType);
        List<TransportRoute> FilterByDateRange(IEnumerable<TransportRoute> routes, DateTime startDate, DateTime endDate);
        List<TransportRoute> FilterByTravelTimeRange(IEnumerable<TransportRoute> routes, int minMinutes, int maxMinutes);
        List<TransportRoute> SortByField(IEnumerable<TransportRoute> routes, RouteSortField field, bool ascending);
    }

    public interface IRouteStatisticsService
    {
        int GetRouteCount(IEnumerable<TransportRoute> routes);
        int GetTotalTravelTime(IEnumerable<TransportRoute> routes);
        double GetAverageTravelTime(IEnumerable<TransportRoute> routes);
        int GetMinTravelTime(IEnumerable<TransportRoute> routes);
        int GetMaxTravelTime(IEnumerable<TransportRoute> routes);
        Dictionary<string, int> GetCountByTransportType(IEnumerable<TransportRoute> routes);
        Dictionary<string, double> GetAverageTravelTimeByTransportType(IEnumerable<TransportRoute> routes);
    }
}
