namespace Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models
{
    public class TransportRoute
    {
        public string TransportType { get; set; } = string.Empty;
        public string RouteNumber { get; set; } = string.Empty;
        public DateTime LaunchDate { get; set; } = DateTime.Today;
        public string StartStop { get; set; } = string.Empty;
        public string EndStop { get; set; } = string.Empty;
        public int TravelTimeMinutes { get; set; }
        public string Note { get; set; } = string.Empty;

        public TransportRoute Clone()
        {
            return new TransportRoute
            {
                TransportType = TransportType,
                RouteNumber = RouteNumber,
                LaunchDate = LaunchDate,
                StartStop = StartStop,
                EndStop = EndStop,
                TravelTimeMinutes = TravelTimeMinutes,
                Note = Note
            };
        }
    }

    public enum RouteSortField
    {
        RouteNumber,
        TransportType,
        LaunchDate,
        StartStop,
        EndStop,
        TravelTimeMinutes
    }
}
