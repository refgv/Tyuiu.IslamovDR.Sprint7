using System.Globalization;
using System.Text;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Interfaces;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Services
{
    public class RouteCsvService : IRouteCsvService
    {
        private const string CsvHeader = "Вид транспорта;Номер маршрута;Дата введения;Начальная остановка;Конечная остановка;Время в пути (мин);Примечание";
        private static readonly string[] DateFormats = { "yyyy-MM-dd", "dd.MM.yyyy", "d.M.yyyy" };

        public List<TransportRoute> LoadFromCsv(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не указан.", nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Файл CSV не найден.", filePath);
            }

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            List<TransportRoute> routes = new List<TransportRoute>();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                if (i == 0 && IsHeaderLine(line))
                {
                    continue;
                }

                routes.Add(ParseCsvLine(line));
            }

            return routes;
        }

        public void SaveToCsv(string filePath, IEnumerable<TransportRoute> routes)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не указан.", nameof(filePath));
            }

            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            List<string> lines = new List<string> { CsvHeader };
            foreach (TransportRoute route in routes)
            {
                lines.Add(FormatCsvLine(route));
            }

            File.WriteAllLines(filePath, lines, new UTF8Encoding(true));
        }

        public TransportRoute ParseCsvLine(string line)
        {
            string[] parts = line.Split(';');
            if (parts.Length < 6)
            {
                throw new FormatException($"Некорректный формат строки CSV: \"{line}\"");
            }

            string dateText = parts[2].Trim();
            if (!DateTime.TryParseExact(dateText, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime launchDate)
                && !DateTime.TryParse(dateText, CultureInfo.CurrentCulture, DateTimeStyles.None, out launchDate))
            {
                throw new FormatException($"Некорректный формат даты: \"{dateText}\"");
            }

            string timeText = parts[5].Trim();
            if (!int.TryParse(timeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int travelMinutes) || travelMinutes < 0)
            {
                throw new FormatException($"Некорректное время в пути: \"{timeText}\"");
            }

            return new TransportRoute
            {
                TransportType = parts[0].Trim(),
                RouteNumber = parts[1].Trim(),
                LaunchDate = launchDate.Date,
                StartStop = parts[3].Trim(),
                EndStop = parts[4].Trim(),
                TravelTimeMinutes = travelMinutes,
                Note = parts.Length > 6 ? parts[6].Trim() : string.Empty
            };
        }

        public string FormatCsvLine(TransportRoute route)
        {
            return string.Join(";",
                Sanitize(route.TransportType),
                Sanitize(route.RouteNumber),
                route.LaunchDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Sanitize(route.StartStop),
                Sanitize(route.EndStop),
                route.TravelTimeMinutes.ToString(CultureInfo.InvariantCulture),
                Sanitize(route.Note));
        }

        private static bool IsHeaderLine(string line)
        {
            return line.StartsWith("Вид транспорта", StringComparison.OrdinalIgnoreCase)
                || line.StartsWith("TransportType", StringComparison.OrdinalIgnoreCase);
        }

        private static string Sanitize(string? value)
        {
            return (value ?? string.Empty).Replace(';', ',').Replace('\r', ' ').Replace('\n', ' ').Trim();
        }
    }
}
