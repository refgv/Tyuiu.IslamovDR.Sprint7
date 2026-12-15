using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Services;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14
{
    public partial class FormRouteEditor_IDR : Form
    {
        public TransportRoute RouteResult { get; private set; } = new TransportRoute();

        public FormRouteEditor_IDR(TransportRoute? existingRoute = null)
        {
            InitializeComponent();

            if (existingRoute != null)
            {
                Text = "Редактирование маршрута — Городской транспорт";
                comboBoxTransportType_IDR.Text = existingRoute.TransportType;
                textBoxRouteNumber_IDR.Text = existingRoute.RouteNumber;
                dateTimePickerLaunchDate_IDR.Value = existingRoute.LaunchDate >= dateTimePickerLaunchDate_IDR.MinDate
                    ? existingRoute.LaunchDate
                    : DateTime.Today;
                textBoxStartStop_IDR.Text = existingRoute.StartStop;
                textBoxEndStop_IDR.Text = existingRoute.EndStop;
                numericUpDownTravelTime_IDR.Value = Math.Clamp(existingRoute.TravelTimeMinutes, 1, 600);
                textBoxNote_IDR.Text = existingRoute.Note;
            }
            else
            {
                Text = "Добавление маршрута — Городской транспорт";
                dateTimePickerLaunchDate_IDR.Value = DateTime.Today;
            }
        }

        private void buttonSaveRoute_IDR_Click(object? sender, EventArgs e)
        {
            TransportRoute candidate = new TransportRoute
            {
                TransportType = comboBoxTransportType_IDR.Text.Trim(),
                RouteNumber = textBoxRouteNumber_IDR.Text.Trim(),
                LaunchDate = dateTimePickerLaunchDate_IDR.Value.Date,
                StartStop = textBoxStartStop_IDR.Text.Trim(),
                EndStop = textBoxEndStop_IDR.Text.Trim(),
                TravelTimeMinutes = (int)numericUpDownTravelTime_IDR.Value,
                Note = textBoxNote_IDR.Text.Trim()
            };

            try
            {
                RouteRepository.ValidateRoute(candidate);
                RouteResult = candidate;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
