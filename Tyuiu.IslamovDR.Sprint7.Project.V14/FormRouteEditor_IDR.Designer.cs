namespace Tyuiu.IslamovDR.Sprint7.Project.V14
{
    partial class FormRouteEditor_IDR
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tableLayoutPanelEditor_IDR = null!;
        private Label labelTransportType_IDR = null!;
        private ComboBox comboBoxTransportType_IDR = null!;
        private Label labelRouteNumber_IDR = null!;
        private TextBox textBoxRouteNumber_IDR = null!;
        private Label labelLaunchDate_IDR = null!;
        private DateTimePicker dateTimePickerLaunchDate_IDR = null!;
        private Label labelStartStop_IDR = null!;
        private TextBox textBoxStartStop_IDR = null!;
        private Label labelEndStop_IDR = null!;
        private TextBox textBoxEndStop_IDR = null!;
        private Label labelTravelTime_IDR = null!;
        private NumericUpDown numericUpDownTravelTime_IDR = null!;
        private Label labelNote_IDR = null!;
        private TextBox textBoxNote_IDR = null!;
        private FlowLayoutPanel flowLayoutPanelButtonsEditor_IDR = null!;
        private Button buttonSaveRoute_IDR = null!;
        private Button buttonCancelRoute_IDR = null!;
        private ToolTip toolTipEditor_IDR = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tableLayoutPanelEditor_IDR = new TableLayoutPanel();
            labelTransportType_IDR = new Label();
            comboBoxTransportType_IDR = new ComboBox();
            labelRouteNumber_IDR = new Label();
            textBoxRouteNumber_IDR = new TextBox();
            labelLaunchDate_IDR = new Label();
            dateTimePickerLaunchDate_IDR = new DateTimePicker();
            labelStartStop_IDR = new Label();
            textBoxStartStop_IDR = new TextBox();
            labelEndStop_IDR = new Label();
            textBoxEndStop_IDR = new TextBox();
            labelTravelTime_IDR = new Label();
            numericUpDownTravelTime_IDR = new NumericUpDown();
            labelNote_IDR = new Label();
            textBoxNote_IDR = new TextBox();
            flowLayoutPanelButtonsEditor_IDR = new FlowLayoutPanel();
            buttonSaveRoute_IDR = new Button();
            buttonCancelRoute_IDR = new Button();
            toolTipEditor_IDR = new ToolTip(components);

            tableLayoutPanelEditor_IDR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTravelTime_IDR).BeginInit();
            flowLayoutPanelButtonsEditor_IDR.SuspendLayout();
            SuspendLayout();

            tableLayoutPanelEditor_IDR.ColumnCount = 2;
            tableLayoutPanelEditor_IDR.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            tableLayoutPanelEditor_IDR.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelEditor_IDR.Dock = DockStyle.Fill;
            tableLayoutPanelEditor_IDR.Name = "tableLayoutPanelEditor_IDR";
            tableLayoutPanelEditor_IDR.Padding = new Padding(14, 14, 14, 8);
            tableLayoutPanelEditor_IDR.RowCount = 7;
            for (int i = 0; i < 6; i++)
            {
                tableLayoutPanelEditor_IDR.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            }
            tableLayoutPanelEditor_IDR.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            labelTransportType_IDR.Anchor = AnchorStyles.Left;
            labelTransportType_IDR.AutoSize = true;
            labelTransportType_IDR.Name = "labelTransportType_IDR";
            labelTransportType_IDR.Text = "Вид транспорта:";

            comboBoxTransportType_IDR.Dock = DockStyle.Fill;
            comboBoxTransportType_IDR.DropDownStyle = ComboBoxStyle.DropDown;
            comboBoxTransportType_IDR.Items.AddRange(new object[] { "Автобус", "Троллейбус", "Трамвай", "Маршрутка", "Электробус" });
            comboBoxTransportType_IDR.Name = "comboBoxTransportType_IDR";
            comboBoxTransportType_IDR.Text = "Автобус";
            toolTipEditor_IDR.SetToolTip(comboBoxTransportType_IDR, "Выберите или введите вид городского транспорта");

            labelRouteNumber_IDR.Anchor = AnchorStyles.Left;
            labelRouteNumber_IDR.AutoSize = true;
            labelRouteNumber_IDR.Name = "labelRouteNumber_IDR";
            labelRouteNumber_IDR.Text = "Номер маршрута:";

            textBoxRouteNumber_IDR.Dock = DockStyle.Fill;
            textBoxRouteNumber_IDR.Name = "textBoxRouteNumber_IDR";
            toolTipEditor_IDR.SetToolTip(textBoxRouteNumber_IDR, "Укажите номер маршрута (например, 14 или 30А)");

            labelLaunchDate_IDR.Anchor = AnchorStyles.Left;
            labelLaunchDate_IDR.AutoSize = true;
            labelLaunchDate_IDR.Name = "labelLaunchDate_IDR";
            labelLaunchDate_IDR.Text = "Дата введения:";

            dateTimePickerLaunchDate_IDR.Dock = DockStyle.Fill;
            dateTimePickerLaunchDate_IDR.Format = DateTimePickerFormat.Short;
            dateTimePickerLaunchDate_IDR.Name = "dateTimePickerLaunchDate_IDR";
            toolTipEditor_IDR.SetToolTip(dateTimePickerLaunchDate_IDR, "Укажите дату ввода маршрута в эксплуатацию");

            labelStartStop_IDR.Anchor = AnchorStyles.Left;
            labelStartStop_IDR.AutoSize = true;
            labelStartStop_IDR.Name = "labelStartStop_IDR";
            labelStartStop_IDR.Text = "Начальная остановка:";

            textBoxStartStop_IDR.Dock = DockStyle.Fill;
            textBoxStartStop_IDR.Name = "textBoxStartStop_IDR";
            toolTipEditor_IDR.SetToolTip(textBoxStartStop_IDR, "Название начальной остановки маршрута");

            labelEndStop_IDR.Anchor = AnchorStyles.Left;
            labelEndStop_IDR.AutoSize = true;
            labelEndStop_IDR.Name = "labelEndStop_IDR";
            labelEndStop_IDR.Text = "Конечная остановка:";

            textBoxEndStop_IDR.Dock = DockStyle.Fill;
            textBoxEndStop_IDR.Name = "textBoxEndStop_IDR";
            toolTipEditor_IDR.SetToolTip(textBoxEndStop_IDR, "Название конечной остановки маршрута");

            labelTravelTime_IDR.Anchor = AnchorStyles.Left;
            labelTravelTime_IDR.AutoSize = true;
            labelTravelTime_IDR.Name = "labelTravelTime_IDR";
            labelTravelTime_IDR.Text = "Время в пути (мин):";

            numericUpDownTravelTime_IDR.Dock = DockStyle.Left;
            numericUpDownTravelTime_IDR.Maximum = 600;
            numericUpDownTravelTime_IDR.Minimum = 1;
            numericUpDownTravelTime_IDR.Name = "numericUpDownTravelTime_IDR";
            numericUpDownTravelTime_IDR.Size = new Size(110, 23);
            numericUpDownTravelTime_IDR.Value = 30;
            toolTipEditor_IDR.SetToolTip(numericUpDownTravelTime_IDR, "Средняя длительность поездки в минутах (от 1 до 600)");

            labelNote_IDR.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelNote_IDR.AutoSize = true;
            labelNote_IDR.Margin = new Padding(3, 6, 3, 0);
            labelNote_IDR.Name = "labelNote_IDR";
            labelNote_IDR.Text = "Примечание:";

            textBoxNote_IDR.Dock = DockStyle.Fill;
            textBoxNote_IDR.Multiline = true;
            textBoxNote_IDR.Name = "textBoxNote_IDR";
            toolTipEditor_IDR.SetToolTip(textBoxNote_IDR, "Дополнительные сведения о маршруте (необязательно)");

            tableLayoutPanelEditor_IDR.Controls.Add(labelTransportType_IDR, 0, 0);
            tableLayoutPanelEditor_IDR.Controls.Add(comboBoxTransportType_IDR, 1, 0);
            tableLayoutPanelEditor_IDR.Controls.Add(labelRouteNumber_IDR, 0, 1);
            tableLayoutPanelEditor_IDR.Controls.Add(textBoxRouteNumber_IDR, 1, 1);
            tableLayoutPanelEditor_IDR.Controls.Add(labelLaunchDate_IDR, 0, 2);
            tableLayoutPanelEditor_IDR.Controls.Add(dateTimePickerLaunchDate_IDR, 1, 2);
            tableLayoutPanelEditor_IDR.Controls.Add(labelStartStop_IDR, 0, 3);
            tableLayoutPanelEditor_IDR.Controls.Add(textBoxStartStop_IDR, 1, 3);
            tableLayoutPanelEditor_IDR.Controls.Add(labelEndStop_IDR, 0, 4);
            tableLayoutPanelEditor_IDR.Controls.Add(textBoxEndStop_IDR, 1, 4);
            tableLayoutPanelEditor_IDR.Controls.Add(labelTravelTime_IDR, 0, 5);
            tableLayoutPanelEditor_IDR.Controls.Add(numericUpDownTravelTime_IDR, 1, 5);
            tableLayoutPanelEditor_IDR.Controls.Add(labelNote_IDR, 0, 6);
            tableLayoutPanelEditor_IDR.Controls.Add(textBoxNote_IDR, 1, 6);

            flowLayoutPanelButtonsEditor_IDR.Dock = DockStyle.Bottom;
            flowLayoutPanelButtonsEditor_IDR.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanelButtonsEditor_IDR.Name = "flowLayoutPanelButtonsEditor_IDR";
            flowLayoutPanelButtonsEditor_IDR.Padding = new Padding(12, 8, 12, 12);
            flowLayoutPanelButtonsEditor_IDR.Size = new Size(460, 52);

            buttonCancelRoute_IDR.DialogResult = DialogResult.Cancel;
            buttonCancelRoute_IDR.Name = "buttonCancelRoute_IDR";
            buttonCancelRoute_IDR.Size = new Size(104, 30);
            buttonCancelRoute_IDR.Text = "Отмена";
            buttonCancelRoute_IDR.UseVisualStyleBackColor = true;
            toolTipEditor_IDR.SetToolTip(buttonCancelRoute_IDR, "Закрыть окно без сохранения");

            buttonSaveRoute_IDR.BackColor = Color.FromArgb(24, 90, 157);
            buttonSaveRoute_IDR.FlatStyle = FlatStyle.Flat;
            buttonSaveRoute_IDR.ForeColor = Color.White;
            buttonSaveRoute_IDR.Name = "buttonSaveRoute_IDR";
            buttonSaveRoute_IDR.Size = new Size(116, 30);
            buttonSaveRoute_IDR.Text = "Сохранить";
            buttonSaveRoute_IDR.UseVisualStyleBackColor = false;
            buttonSaveRoute_IDR.Click += buttonSaveRoute_IDR_Click;
            toolTipEditor_IDR.SetToolTip(buttonSaveRoute_IDR, "Сохранить данные маршрута");

            flowLayoutPanelButtonsEditor_IDR.Controls.Add(buttonCancelRoute_IDR);
            flowLayoutPanelButtonsEditor_IDR.Controls.Add(buttonSaveRoute_IDR);

            AcceptButton = buttonSaveRoute_IDR;
            CancelButton = buttonCancelRoute_IDR;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 360);
            Controls.Add(tableLayoutPanelEditor_IDR);
            Controls.Add(flowLayoutPanelButtonsEditor_IDR);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRouteEditor_IDR";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Маршрут городского транспорта";

            tableLayoutPanelEditor_IDR.ResumeLayout(false);
            tableLayoutPanelEditor_IDR.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTravelTime_IDR).EndInit();
            flowLayoutPanelButtonsEditor_IDR.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
