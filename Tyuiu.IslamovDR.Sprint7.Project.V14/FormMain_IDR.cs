using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Interfaces;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Models;
using Tyuiu.IslamovDR.Sprint7.Project.V14.Lib.Services;

namespace Tyuiu.IslamovDR.Sprint7.Project.V14
{
    public partial class FormMain_IDR : Form
    {
        private readonly IRouteCsvService csvService = new RouteCsvService();
        private readonly IRouteQueryService queryService = new RouteQueryService();
        private readonly IRouteStatisticsService statisticsService = new RouteStatisticsService();
        private readonly RouteRepository repository = new RouteRepository();

        private List<TransportRoute> displayedRoutes = new List<TransportRoute>();
        private string currentFilePath = string.Empty;
        private bool isUpdatingControls;

        public FormMain_IDR()
        {
            InitializeComponent();
            InitializeGridColumns();
        }

        private void InitializeGridColumns()
        {
            dataGridViewRoutes_IDR.AutoGenerateColumns = false;
            dataGridViewRoutes_IDR.Columns.Clear();

            dataGridViewRoutes_IDR.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "columnTransportType_IDR",
                HeaderText = "Вид транспорта",
                FillWeight = 95
            });
            dataGridViewRoutes_IDR.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "columnRouteNumber_IDR",
                HeaderText = "№ маршрута",
                FillWeight = 75
            });
            dataGridViewRoutes_IDR.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "columnLaunchDate_IDR",
                HeaderText = "Дата введения",
                FillWeight = 90
            });
            dataGridViewRoutes_IDR.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "columnStartStop_IDR",
                HeaderText = "Начальная остановка",
                FillWeight = 125
            });
            dataGridViewRoutes_IDR.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "columnEndStop_IDR",
                HeaderText = "Конечная остановка",
                FillWeight = 125
            });
            dataGridViewRoutes_IDR.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "columnTravelTime_IDR",
                HeaderText = "Время (мин)",
                FillWeight = 75
            });
            dataGridViewRoutes_IDR.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "columnNote_IDR",
                HeaderText = "Примечание",
                FillWeight = 135
            });
        }

        private void FormMain_IDR_Load(object? sender, EventArgs e)
        {
            string defaultCsv = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "RoutesData.csv");
            if (File.Exists(defaultCsv))
            {
                LoadCsvFile(defaultCsv);
            }
            else
            {
                RefreshView();
            }
        }

        private void LoadCsvFile(string filePath)
        {
            try
            {
                List<TransportRoute> loaded = csvService.LoadFromCsv(filePath);
                repository.ReplaceAll(loaded);
                currentFilePath = filePath;
                UpdateTransportFilterItems();
                RefreshView();
                toolStripStatusLabelFile_IDR.Text = "Файл: " + currentFilePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить файл CSV:\n" + ex.Message, "Ошибка чтения файла", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTransportFilterItems()
        {
            isUpdatingControls = true;
            try
            {
                string previous = comboBoxFilterTransport_IDR.SelectedItem?.ToString() ?? "Все";
                List<string> types = new List<string> { "Все" };
                types.AddRange(repository.GetAll()
                    .Select(r => r.TransportType)
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .Distinct(StringComparer.CurrentCultureIgnoreCase)
                    .OrderBy(t => t, StringComparer.CurrentCultureIgnoreCase));

                comboBoxFilterTransport_IDR.Items.Clear();
                foreach (string type in types)
                {
                    comboBoxFilterTransport_IDR.Items.Add(type);
                }

                int idx = types.FindIndex(t => t.Equals(previous, StringComparison.CurrentCultureIgnoreCase));
                comboBoxFilterTransport_IDR.SelectedIndex = idx >= 0 ? idx : 0;
            }
            finally
            {
                isUpdatingControls = false;
            }
        }

        private void RefreshView()
        {
            IEnumerable<TransportRoute> data = repository.GetAll();

            data = queryService.Search(data, textBoxSearchQuery_IDR.Text);

            string selectedType = comboBoxFilterTransport_IDR.SelectedItem?.ToString() ?? "Все";
            data = queryService.FilterByTransportType(data, selectedType);

            if (checkBoxFilterDate_IDR.Checked)
            {
                data = queryService.FilterByDateRange(data, dateTimePickerDateFrom_IDR.Value, dateTimePickerDateTo_IDR.Value);
            }

            if (checkBoxFilterTime_IDR.Checked)
            {
                data = queryService.FilterByTravelTimeRange(data, (int)numericUpDownTimeMin_IDR.Value, (int)numericUpDownTimeMax_IDR.Value);
            }

            RouteSortField sortField = comboBoxSortField_IDR.SelectedIndex switch
            {
                0 => RouteSortField.RouteNumber,
                1 => RouteSortField.TransportType,
                2 => RouteSortField.LaunchDate,
                3 => RouteSortField.StartStop,
                4 => RouteSortField.EndStop,
                5 => RouteSortField.TravelTimeMinutes,
                _ => RouteSortField.RouteNumber
            };

            displayedRoutes = queryService.SortByField(data, sortField, radioButtonSortAsc_IDR.Checked);

            BindRoutesToGrid();
            UpdateStatistics();
            pictureBoxChartRoutes_IDR.Invalidate();

            toolStripStatusLabelCount_IDR.Text = $"Показано: {displayedRoutes.Count} из {repository.GetAll().Count}";
        }

        private void BindRoutesToGrid()
        {
            dataGridViewRoutes_IDR.Rows.Clear();
            foreach (TransportRoute route in displayedRoutes)
            {
                int rowIndex = dataGridViewRoutes_IDR.Rows.Add(
                    route.TransportType,
                    route.RouteNumber,
                    route.LaunchDate.ToString("dd.MM.yyyy"),
                    route.StartStop,
                    route.EndStop,
                    route.TravelTimeMinutes,
                    route.Note);

                dataGridViewRoutes_IDR.Rows[rowIndex].Tag = route;
            }
        }

        private void UpdateStatistics()
        {
            labelStatCountValue_IDR.Text = statisticsService.GetRouteCount(displayedRoutes).ToString();
            labelStatSumValue_IDR.Text = statisticsService.GetTotalTravelTime(displayedRoutes).ToString();
            labelStatAvgValue_IDR.Text = statisticsService.GetAverageTravelTime(displayedRoutes).ToString("F2");
            labelStatMinValue_IDR.Text = statisticsService.GetMinTravelTime(displayedRoutes).ToString();
            labelStatMaxValue_IDR.Text = statisticsService.GetMaxTravelTime(displayedRoutes).ToString();
        }

        private int FindSelectedRepositoryIndex()
        {
            if (dataGridViewRoutes_IDR.SelectedRows.Count == 0)
            {
                return -1;
            }

            if (dataGridViewRoutes_IDR.SelectedRows[0].Tag is not TransportRoute selectedRoute)
            {
                return -1;
            }

            IReadOnlyList<TransportRoute> all = repository.GetAll();
            for (int i = 0; i < all.Count; i++)
            {
                TransportRoute item = all[i];
                if (item.TransportType == selectedRoute.TransportType
                    && item.RouteNumber == selectedRoute.RouteNumber
                    && item.LaunchDate == selectedRoute.LaunchDate
                    && item.StartStop == selectedRoute.StartStop
                    && item.EndStop == selectedRoute.EndStop
                    && item.TravelTimeMinutes == selectedRoute.TravelTimeMinutes
                    && item.Note == selectedRoute.Note)
                {
                    return i;
                }
            }

            return -1;
        }

        private void actionOpenCsv_IDR_Click(object? sender, EventArgs e)
        {
            if (openFileDialogCsv_IDR.ShowDialog() == DialogResult.OK)
            {
                LoadCsvFile(openFileDialogCsv_IDR.FileName);
            }
        }

        private void actionSaveCsv_IDR_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentFilePath))
            {
                actionSaveAsCsv_IDR_Click(sender, e);
                return;
            }

            SaveToPath(currentFilePath);
        }

        private void actionSaveAsCsv_IDR_Click(object? sender, EventArgs e)
        {
            if (saveFileDialogCsv_IDR.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = saveFileDialogCsv_IDR.FileName;
                SaveToPath(currentFilePath);
            }
        }

        private void SaveToPath(string filePath)
        {
            try
            {
                csvService.SaveToCsv(filePath, repository.GetAll());
                toolStripStatusLabelFile_IDR.Text = "Сохранено: " + filePath;
                MessageBox.Show("Данные успешно сохранены в файл:\n" + filePath, "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void actionAddRoute_IDR_Click(object? sender, EventArgs e)
        {
            using FormRouteEditor_IDR editor = new FormRouteEditor_IDR();
            if (editor.ShowDialog(this) == DialogResult.OK)
            {
                repository.Add(editor.RouteResult);
                UpdateTransportFilterItems();
                RefreshView();
            }
        }

        private void actionEditRoute_IDR_Click(object? sender, EventArgs e)
        {
            int repoIndex = FindSelectedRepositoryIndex();
            if (repoIndex < 0)
            {
                MessageBox.Show("Выберите маршрут в таблице для редактирования.", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using FormRouteEditor_IDR editor = new FormRouteEditor_IDR(repository.GetAll()[repoIndex]);
            if (editor.ShowDialog(this) == DialogResult.OK)
            {
                repository.Update(repoIndex, editor.RouteResult);
                UpdateTransportFilterItems();
                RefreshView();
            }
        }

        private void actionDeleteRoute_IDR_Click(object? sender, EventArgs e)
        {
            int repoIndex = FindSelectedRepositoryIndex();
            if (repoIndex < 0)
            {
                MessageBox.Show("Выберите маршрут в таблице для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TransportRoute target = repository.GetAll()[repoIndex];
            DialogResult confirm = MessageBox.Show(
                $"Удалить маршрут «{target.TransportType} №{target.RouteNumber} ({target.StartStop} — {target.EndStop})»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                repository.RemoveAt(repoIndex);
                UpdateTransportFilterItems();
                RefreshView();
            }
        }

        private void dataGridViewRoutes_IDR_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                actionEditRoute_IDR_Click(sender, EventArgs.Empty);
            }
        }

        private void checkBoxFilterDate_IDR_CheckedChanged(object? sender, EventArgs e)
        {
            dateTimePickerDateFrom_IDR.Enabled = checkBoxFilterDate_IDR.Checked;
            dateTimePickerDateTo_IDR.Enabled = checkBoxFilterDate_IDR.Checked;
            RefreshView();
        }

        private void checkBoxFilterTime_IDR_CheckedChanged(object? sender, EventArgs e)
        {
            numericUpDownTimeMin_IDR.Enabled = checkBoxFilterTime_IDR.Checked;
            numericUpDownTimeMax_IDR.Enabled = checkBoxFilterTime_IDR.Checked;
            RefreshView();
        }

        private void filterOrSortControl_IDR_Changed(object? sender, EventArgs e)
        {
            if (!isUpdatingControls)
            {
                RefreshView();
            }
        }

        private void buttonResetFilters_IDR_Click(object? sender, EventArgs e)
        {
            isUpdatingControls = true;
            try
            {
                textBoxSearchQuery_IDR.Clear();
                if (comboBoxFilterTransport_IDR.Items.Count > 0)
                {
                    comboBoxFilterTransport_IDR.SelectedIndex = 0;
                }
                checkBoxFilterDate_IDR.Checked = false;
                dateTimePickerDateFrom_IDR.Enabled = false;
                dateTimePickerDateTo_IDR.Enabled = false;
                dateTimePickerDateFrom_IDR.Value = new DateTime(2010, 1, 1);
                dateTimePickerDateTo_IDR.Value = DateTime.Today;

                checkBoxFilterTime_IDR.Checked = false;
                numericUpDownTimeMin_IDR.Enabled = false;
                numericUpDownTimeMax_IDR.Enabled = false;
                numericUpDownTimeMin_IDR.Value = 1;
                numericUpDownTimeMax_IDR.Value = 120;

                comboBoxSortField_IDR.SelectedIndex = 0;
                radioButtonSortAsc_IDR.Checked = true;
            }
            finally
            {
                isUpdatingControls = false;
            }

            RefreshView();
        }

        private void comboBoxChartMode_IDR_SelectedIndexChanged(object? sender, EventArgs e)
        {
            pictureBoxChartRoutes_IDR.Invalidate();
        }

        private void pictureBoxChartRoutes_IDR_Resize(object? sender, EventArgs e)
        {
            pictureBoxChartRoutes_IDR.Invalidate();
        }

        private void pictureBoxChartRoutes_IDR_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            List<(string Label, double Value)> chartData = BuildChartSeries();

            using Font titleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Font labelFont = new Font("Segoe UI", 8F);

            if (chartData.Count == 0)
            {
                g.DrawString("Нет данных для построения графика", titleFont, Brushes.Gray, 16, 16);
                return;
            }

            int padLeft = 42;
            int padRight = 16;
            int padTop = 30;
            int padBottom = 46;

            int plotW = Math.Max(40, pictureBoxChartRoutes_IDR.Width - padLeft - padRight);
            int plotH = Math.Max(40, pictureBoxChartRoutes_IDR.Height - padTop - padBottom);

            double maxVal = chartData.Max(x => x.Value);
            if (maxVal <= 0)
            {
                maxVal = 1;
            }

            using Pen gridPen = new Pen(Color.FromArgb(230, 236, 242), 1);
            using Pen axisPen = new Pen(Color.FromArgb(120, 130, 145), 1);
            using StringFormat rightAlign = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            using StringFormat centerAlign = new StringFormat { Alignment = StringAlignment.Center };

            int gridSteps = 4;
            for (int s = 0; s <= gridSteps; s++)
            {
                float y = padTop + plotH - (float)s / gridSteps * plotH;
                double tickVal = maxVal * s / gridSteps;
                g.DrawLine(gridPen, padLeft, y, padLeft + plotW, y);
                g.DrawString(tickVal.ToString("0.#"), labelFont, Brushes.DimGray, new RectangleF(2, y - 8, padLeft - 6, 16), rightAlign);
            }

            g.DrawLine(axisPen, padLeft, padTop, padLeft, padTop + plotH);
            g.DrawLine(axisPen, padLeft, padTop + plotH, padLeft + plotW, padTop + plotH);

            Color[] palette =
            {
                Color.FromArgb(37, 116, 196),
                Color.FromArgb(46, 156, 122),
                Color.FromArgb(230, 138, 46),
                Color.FromArgb(126, 97, 194),
                Color.FromArgb(207, 86, 102)
            };

            float slotW = (float)plotW / chartData.Count;
            float barW = Math.Max(8f, Math.Min(48f, slotW * 0.65f));

            for (int i = 0; i < chartData.Count; i++)
            {
                float x = padLeft + i * slotW + (slotW - barW) / 2f;
                float barH = (float)(chartData[i].Value / maxVal * plotH);
                float y = padTop + plotH - barH;

                using SolidBrush barBrush = new SolidBrush(palette[i % palette.Length]);
                g.FillRectangle(barBrush, x, y, barW, barH);

                string valText = chartData[i].Value.ToString("0.#");
                g.DrawString(valText, labelFont, Brushes.Black, new RectangleF(x - 10, y - 16, barW + 20, 16), centerAlign);

                string xLabel = chartData[i].Label;
                if (xLabel.Length > 10)
                {
                    xLabel = xLabel.Substring(0, 9) + "…";
                }
                g.DrawString(xLabel, labelFont, Brushes.Black, new RectangleF(x - 14, padTop + plotH + 4, barW + 28, 34), centerAlign);
            }
        }

        private List<(string Label, double Value)> BuildChartSeries()
        {
            return comboBoxChartMode_IDR.SelectedIndex switch
            {
                1 => statisticsService.GetCountByTransportType(displayedRoutes)
                    .Select(kv => (kv.Key, (double)kv.Value))
                    .ToList(),
                2 => statisticsService.GetAverageTravelTimeByTransportType(displayedRoutes)
                    .Select(kv => (kv.Key, kv.Value))
                    .ToList(),
                _ => displayedRoutes
                    .Select(r => ("№" + r.RouteNumber, (double)r.TravelTimeMinutes))
                    .ToList()
            };
        }

        private void actionOpenManual_IDR_Click(object? sender, EventArgs e)
        {
            using FormManual_IDR manual = new FormManual_IDR();
            manual.ShowDialog(this);
        }

        private void actionOpenAbout_IDR_Click(object? sender, EventArgs e)
        {
            using FormAbout_IDR about = new FormAbout_IDR();
            about.ShowDialog(this);
        }

        private void toolStripMenuItemExitApp_IDR_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
