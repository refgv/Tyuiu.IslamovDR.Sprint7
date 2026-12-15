namespace Tyuiu.IslamovDR.Sprint7.Project.V14
{
    partial class FormMain_IDR
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStripMain_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemFile_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemOpenCsv_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemSaveCsv_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemSaveAsCsv_IDR = null!;
        private ToolStripSeparator toolStripSeparatorFile_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemExitApp_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemEdit_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemAddRoute_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemEditRoute_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemDeleteRoute_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemHelp_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemManual_IDR = null!;
        private ToolStripMenuItem toolStripMenuItemAbout_IDR = null!;

        private ToolStrip toolStripMain_IDR = null!;
        private ToolStripButton toolStripButtonOpenCsv_IDR = null!;
        private ToolStripButton toolStripButtonSaveCsv_IDR = null!;
        private ToolStripSeparator toolStripSeparatorMain1_IDR = null!;
        private ToolStripButton toolStripButtonAddRoute_IDR = null!;
        private ToolStripButton toolStripButtonEditRoute_IDR = null!;
        private ToolStripButton toolStripButtonDeleteRoute_IDR = null!;
        private ToolStripSeparator toolStripSeparatorMain2_IDR = null!;
        private ToolStripButton toolStripButtonManual_IDR = null!;
        private ToolStripButton toolStripButtonAbout_IDR = null!;

        private GroupBox groupBoxFilterSort_IDR = null!;
        private Label labelSearchQuery_IDR = null!;
        private TextBox textBoxSearchQuery_IDR = null!;
        private Label labelFilterTransport_IDR = null!;
        private ComboBox comboBoxFilterTransport_IDR = null!;
        private CheckBox checkBoxFilterDate_IDR = null!;
        private DateTimePicker dateTimePickerDateFrom_IDR = null!;
        private Label labelDateSeparator_IDR = null!;
        private DateTimePicker dateTimePickerDateTo_IDR = null!;
        private CheckBox checkBoxFilterTime_IDR = null!;
        private NumericUpDown numericUpDownTimeMin_IDR = null!;
        private Label labelTimeSeparator_IDR = null!;
        private NumericUpDown numericUpDownTimeMax_IDR = null!;
        private Label labelSortField_IDR = null!;
        private ComboBox comboBoxSortField_IDR = null!;
        private RadioButton radioButtonSortAsc_IDR = null!;
        private RadioButton radioButtonSortDesc_IDR = null!;
        private Button buttonResetFilters_IDR = null!;

        private SplitContainer splitContainerContent_IDR = null!;
        private GroupBox groupBoxRoutesTable_IDR = null!;
        private DataGridView dataGridViewRoutes_IDR = null!;
        private Panel panelRightAnalytics_IDR = null!;
        private GroupBox groupBoxStatistics_IDR = null!;
        private TableLayoutPanel tableLayoutPanelStats_IDR = null!;
        private Label labelStatCountCaption_IDR = null!;
        private Label labelStatCountValue_IDR = null!;
        private Label labelStatSumCaption_IDR = null!;
        private Label labelStatSumValue_IDR = null!;
        private Label labelStatAvgCaption_IDR = null!;
        private Label labelStatAvgValue_IDR = null!;
        private Label labelStatMinCaption_IDR = null!;
        private Label labelStatMinValue_IDR = null!;
        private Label labelStatMaxCaption_IDR = null!;
        private Label labelStatMaxValue_IDR = null!;

        private GroupBox groupBoxChart_IDR = null!;
        private Panel panelChartControls_IDR = null!;
        private Label labelChartMode_IDR = null!;
        private ComboBox comboBoxChartMode_IDR = null!;
        private PictureBox pictureBoxChartRoutes_IDR = null!;

        private StatusStrip statusStripMain_IDR = null!;
        private ToolStripStatusLabel toolStripStatusLabelFile_IDR = null!;
        private ToolStripStatusLabel toolStripStatusLabelCount_IDR = null!;

        private OpenFileDialog openFileDialogCsv_IDR = null!;
        private SaveFileDialog saveFileDialogCsv_IDR = null!;
        private ToolTip toolTipMain_IDR = null!;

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

            menuStripMain_IDR = new MenuStrip();
            toolStripMenuItemFile_IDR = new ToolStripMenuItem();
            toolStripMenuItemOpenCsv_IDR = new ToolStripMenuItem();
            toolStripMenuItemSaveCsv_IDR = new ToolStripMenuItem();
            toolStripMenuItemSaveAsCsv_IDR = new ToolStripMenuItem();
            toolStripSeparatorFile_IDR = new ToolStripSeparator();
            toolStripMenuItemExitApp_IDR = new ToolStripMenuItem();
            toolStripMenuItemEdit_IDR = new ToolStripMenuItem();
            toolStripMenuItemAddRoute_IDR = new ToolStripMenuItem();
            toolStripMenuItemEditRoute_IDR = new ToolStripMenuItem();
            toolStripMenuItemDeleteRoute_IDR = new ToolStripMenuItem();
            toolStripMenuItemHelp_IDR = new ToolStripMenuItem();
            toolStripMenuItemManual_IDR = new ToolStripMenuItem();
            toolStripMenuItemAbout_IDR = new ToolStripMenuItem();

            toolStripMain_IDR = new ToolStrip();
            toolStripButtonOpenCsv_IDR = new ToolStripButton();
            toolStripButtonSaveCsv_IDR = new ToolStripButton();
            toolStripSeparatorMain1_IDR = new ToolStripSeparator();
            toolStripButtonAddRoute_IDR = new ToolStripButton();
            toolStripButtonEditRoute_IDR = new ToolStripButton();
            toolStripButtonDeleteRoute_IDR = new ToolStripButton();
            toolStripSeparatorMain2_IDR = new ToolStripSeparator();
            toolStripButtonManual_IDR = new ToolStripButton();
            toolStripButtonAbout_IDR = new ToolStripButton();

            groupBoxFilterSort_IDR = new GroupBox();
            labelSearchQuery_IDR = new Label();
            textBoxSearchQuery_IDR = new TextBox();
            labelFilterTransport_IDR = new Label();
            comboBoxFilterTransport_IDR = new ComboBox();
            checkBoxFilterDate_IDR = new CheckBox();
            dateTimePickerDateFrom_IDR = new DateTimePicker();
            labelDateSeparator_IDR = new Label();
            dateTimePickerDateTo_IDR = new DateTimePicker();
            checkBoxFilterTime_IDR = new CheckBox();
            numericUpDownTimeMin_IDR = new NumericUpDown();
            labelTimeSeparator_IDR = new Label();
            numericUpDownTimeMax_IDR = new NumericUpDown();
            labelSortField_IDR = new Label();
            comboBoxSortField_IDR = new ComboBox();
            radioButtonSortAsc_IDR = new RadioButton();
            radioButtonSortDesc_IDR = new RadioButton();
            buttonResetFilters_IDR = new Button();

            splitContainerContent_IDR = new SplitContainer();
            groupBoxRoutesTable_IDR = new GroupBox();
            dataGridViewRoutes_IDR = new DataGridView();
            panelRightAnalytics_IDR = new Panel();
            groupBoxStatistics_IDR = new GroupBox();
            tableLayoutPanelStats_IDR = new TableLayoutPanel();
            labelStatCountCaption_IDR = new Label();
            labelStatCountValue_IDR = new Label();
            labelStatSumCaption_IDR = new Label();
            labelStatSumValue_IDR = new Label();
            labelStatAvgCaption_IDR = new Label();
            labelStatAvgValue_IDR = new Label();
            labelStatMinCaption_IDR = new Label();
            labelStatMinValue_IDR = new Label();
            labelStatMaxCaption_IDR = new Label();
            labelStatMaxValue_IDR = new Label();

            groupBoxChart_IDR = new GroupBox();
            panelChartControls_IDR = new Panel();
            labelChartMode_IDR = new Label();
            comboBoxChartMode_IDR = new ComboBox();
            pictureBoxChartRoutes_IDR = new PictureBox();

            statusStripMain_IDR = new StatusStrip();
            toolStripStatusLabelFile_IDR = new ToolStripStatusLabel();
            toolStripStatusLabelCount_IDR = new ToolStripStatusLabel();

            openFileDialogCsv_IDR = new OpenFileDialog();
            saveFileDialogCsv_IDR = new SaveFileDialog();
            toolTipMain_IDR = new ToolTip(components);

            menuStripMain_IDR.SuspendLayout();
            toolStripMain_IDR.SuspendLayout();
            groupBoxFilterSort_IDR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTimeMin_IDR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTimeMax_IDR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerContent_IDR).BeginInit();
            splitContainerContent_IDR.Panel1.SuspendLayout();
            splitContainerContent_IDR.Panel2.SuspendLayout();
            splitContainerContent_IDR.SuspendLayout();
            groupBoxRoutesTable_IDR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoutes_IDR).BeginInit();
            panelRightAnalytics_IDR.SuspendLayout();
            groupBoxStatistics_IDR.SuspendLayout();
            tableLayoutPanelStats_IDR.SuspendLayout();
            groupBoxChart_IDR.SuspendLayout();
            panelChartControls_IDR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChartRoutes_IDR).BeginInit();
            statusStripMain_IDR.SuspendLayout();
            SuspendLayout();

            // MenuStrip
            menuStripMain_IDR.Items.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemFile_IDR,
                toolStripMenuItemEdit_IDR,
                toolStripMenuItemHelp_IDR
            });
            menuStripMain_IDR.Name = "menuStripMain_IDR";
            menuStripMain_IDR.Text = "Главное меню";

            toolStripMenuItemFile_IDR.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemOpenCsv_IDR,
                toolStripMenuItemSaveCsv_IDR,
                toolStripMenuItemSaveAsCsv_IDR,
                toolStripSeparatorFile_IDR,
                toolStripMenuItemExitApp_IDR
            });
            toolStripMenuItemFile_IDR.Name = "toolStripMenuItemFile_IDR";
            toolStripMenuItemFile_IDR.Text = "&Файл";

            toolStripMenuItemOpenCsv_IDR.Name = "toolStripMenuItemOpenCsv_IDR";
            toolStripMenuItemOpenCsv_IDR.ShortcutKeys = Keys.Control | Keys.O;
            toolStripMenuItemOpenCsv_IDR.Text = "Открыть CSV...";
            toolStripMenuItemOpenCsv_IDR.Click += actionOpenCsv_IDR_Click;

            toolStripMenuItemSaveCsv_IDR.Name = "toolStripMenuItemSaveCsv_IDR";
            toolStripMenuItemSaveCsv_IDR.ShortcutKeys = Keys.Control | Keys.S;
            toolStripMenuItemSaveCsv_IDR.Text = "Сохранить";
            toolStripMenuItemSaveCsv_IDR.Click += actionSaveCsv_IDR_Click;

            toolStripMenuItemSaveAsCsv_IDR.Name = "toolStripMenuItemSaveAsCsv_IDR";
            toolStripMenuItemSaveAsCsv_IDR.Text = "Сохранить как...";
            toolStripMenuItemSaveAsCsv_IDR.Click += actionSaveAsCsv_IDR_Click;

            toolStripSeparatorFile_IDR.Name = "toolStripSeparatorFile_IDR";

            toolStripMenuItemExitApp_IDR.Name = "toolStripMenuItemExitApp_IDR";
            toolStripMenuItemExitApp_IDR.Text = "Выход";
            toolStripMenuItemExitApp_IDR.Click += toolStripMenuItemExitApp_IDR_Click;

            toolStripMenuItemEdit_IDR.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemAddRoute_IDR,
                toolStripMenuItemEditRoute_IDR,
                toolStripMenuItemDeleteRoute_IDR
            });
            toolStripMenuItemEdit_IDR.Name = "toolStripMenuItemEdit_IDR";
            toolStripMenuItemEdit_IDR.Text = "&Маршруты";

            toolStripMenuItemAddRoute_IDR.Name = "toolStripMenuItemAddRoute_IDR";
            toolStripMenuItemAddRoute_IDR.ShortcutKeys = Keys.Control | Keys.N;
            toolStripMenuItemAddRoute_IDR.Text = "Добавить маршрут...";
            toolStripMenuItemAddRoute_IDR.Click += actionAddRoute_IDR_Click;

            toolStripMenuItemEditRoute_IDR.Name = "toolStripMenuItemEditRoute_IDR";
            toolStripMenuItemEditRoute_IDR.ShortcutKeys = Keys.Control | Keys.E;
            toolStripMenuItemEditRoute_IDR.Text = "Редактировать выбранный...";
            toolStripMenuItemEditRoute_IDR.Click += actionEditRoute_IDR_Click;

            toolStripMenuItemDeleteRoute_IDR.Name = "toolStripMenuItemDeleteRoute_IDR";
            toolStripMenuItemDeleteRoute_IDR.ShortcutKeys = Keys.Delete;
            toolStripMenuItemDeleteRoute_IDR.Text = "Удалить выбранный";
            toolStripMenuItemDeleteRoute_IDR.Click += actionDeleteRoute_IDR_Click;

            toolStripMenuItemHelp_IDR.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemManual_IDR,
                toolStripMenuItemAbout_IDR
            });
            toolStripMenuItemHelp_IDR.Name = "toolStripMenuItemHelp_IDR";
            toolStripMenuItemHelp_IDR.Text = "&Справка";

            toolStripMenuItemManual_IDR.Name = "toolStripMenuItemManual_IDR";
            toolStripMenuItemManual_IDR.ShortcutKeys = Keys.F1;
            toolStripMenuItemManual_IDR.Text = "Руководство пользователя";
            toolStripMenuItemManual_IDR.Click += actionOpenManual_IDR_Click;

            toolStripMenuItemAbout_IDR.Name = "toolStripMenuItemAbout_IDR";
            toolStripMenuItemAbout_IDR.Text = "О программе";
            toolStripMenuItemAbout_IDR.Click += actionOpenAbout_IDR_Click;

            // ToolStrip
            toolStripMain_IDR.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain_IDR.Items.AddRange(new ToolStripItem[]
            {
                toolStripButtonOpenCsv_IDR,
                toolStripButtonSaveCsv_IDR,
                toolStripSeparatorMain1_IDR,
                toolStripButtonAddRoute_IDR,
                toolStripButtonEditRoute_IDR,
                toolStripButtonDeleteRoute_IDR,
                toolStripSeparatorMain2_IDR,
                toolStripButtonManual_IDR,
                toolStripButtonAbout_IDR
            });
            toolStripMain_IDR.Name = "toolStripMain_IDR";
            toolStripMain_IDR.Padding = new Padding(6, 3, 6, 3);

            toolStripButtonOpenCsv_IDR.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpenCsv_IDR.Name = "toolStripButtonOpenCsv_IDR";
            toolStripButtonOpenCsv_IDR.Text = "📂 Открыть CSV";
            toolStripButtonOpenCsv_IDR.ToolTipText = "Загрузить список маршрутов из файла CSV (Ctrl+O)";
            toolStripButtonOpenCsv_IDR.Click += actionOpenCsv_IDR_Click;

            toolStripButtonSaveCsv_IDR.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSaveCsv_IDR.Name = "toolStripButtonSaveCsv_IDR";
            toolStripButtonSaveCsv_IDR.Text = "💾 Сохранить";
            toolStripButtonSaveCsv_IDR.ToolTipText = "Сохранить текущий список маршрутов в файл CSV (Ctrl+S)";
            toolStripButtonSaveCsv_IDR.Click += actionSaveCsv_IDR_Click;

            toolStripSeparatorMain1_IDR.Name = "toolStripSeparatorMain1_IDR";

            toolStripButtonAddRoute_IDR.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAddRoute_IDR.Name = "toolStripButtonAddRoute_IDR";
            toolStripButtonAddRoute_IDR.Text = "➕ Добавить";
            toolStripButtonAddRoute_IDR.ToolTipText = "Добавить новый маршрут городского транспорта (Ctrl+N)";
            toolStripButtonAddRoute_IDR.Click += actionAddRoute_IDR_Click;

            toolStripButtonEditRoute_IDR.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonEditRoute_IDR.Name = "toolStripButtonEditRoute_IDR";
            toolStripButtonEditRoute_IDR.Text = "✏ Изменить";
            toolStripButtonEditRoute_IDR.ToolTipText = "Редактировать выбранный маршрут (Ctrl+E)";
            toolStripButtonEditRoute_IDR.Click += actionEditRoute_IDR_Click;

            toolStripButtonDeleteRoute_IDR.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonDeleteRoute_IDR.Name = "toolStripButtonDeleteRoute_IDR";
            toolStripButtonDeleteRoute_IDR.Text = "🗑 Удалить";
            toolStripButtonDeleteRoute_IDR.ToolTipText = "Удалить выбранный маршрут (Del)";
            toolStripButtonDeleteRoute_IDR.Click += actionDeleteRoute_IDR_Click;

            toolStripSeparatorMain2_IDR.Name = "toolStripSeparatorMain2_IDR";

            toolStripButtonManual_IDR.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonManual_IDR.Name = "toolStripButtonManual_IDR";
            toolStripButtonManual_IDR.Text = "📖 Руководство";
            toolStripButtonManual_IDR.ToolTipText = "Открыть краткое руководство пользователя (F1)";
            toolStripButtonManual_IDR.Click += actionOpenManual_IDR_Click;

            toolStripButtonAbout_IDR.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAbout_IDR.Name = "toolStripButtonAbout_IDR";
            toolStripButtonAbout_IDR.Text = "ℹ О программе";
            toolStripButtonAbout_IDR.ToolTipText = "Сведения о приложении и авторе";
            toolStripButtonAbout_IDR.Click += actionOpenAbout_IDR_Click;

            // Filter & Sort Panel
            groupBoxFilterSort_IDR.Dock = DockStyle.Top;
            groupBoxFilterSort_IDR.Name = "groupBoxFilterSort_IDR";
            groupBoxFilterSort_IDR.Padding = new Padding(8);
            groupBoxFilterSort_IDR.Size = new Size(1160, 92);
            groupBoxFilterSort_IDR.TabStop = false;
            groupBoxFilterSort_IDR.Text = "Поиск, фильтрация и сортировка маршрутов";

            labelSearchQuery_IDR.AutoSize = true;
            labelSearchQuery_IDR.Location = new Point(12, 26);
            labelSearchQuery_IDR.Name = "labelSearchQuery_IDR";
            labelSearchQuery_IDR.Text = "Поиск:";

            textBoxSearchQuery_IDR.Location = new Point(62, 23);
            textBoxSearchQuery_IDR.Name = "textBoxSearchQuery_IDR";
            textBoxSearchQuery_IDR.PlaceholderText = "Номер, остановка, примечание...";
            textBoxSearchQuery_IDR.Size = new Size(210, 23);
            textBoxSearchQuery_IDR.TextChanged += filterOrSortControl_IDR_Changed;
            toolTipMain_IDR.SetToolTip(textBoxSearchQuery_IDR, "Мгновенный поиск по всем столбцам таблицы");

            labelFilterTransport_IDR.AutoSize = true;
            labelFilterTransport_IDR.Location = new Point(286, 26);
            labelFilterTransport_IDR.Name = "labelFilterTransport_IDR";
            labelFilterTransport_IDR.Text = "Транспорт:";

            comboBoxFilterTransport_IDR.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilterTransport_IDR.Items.AddRange(new object[] { "Все", "Автобус", "Троллейбус", "Трамвай", "Маршрутка", "Электробус" });
            comboBoxFilterTransport_IDR.Location = new Point(360, 23);
            comboBoxFilterTransport_IDR.Name = "comboBoxFilterTransport_IDR";
            comboBoxFilterTransport_IDR.SelectedIndex = 0;
            comboBoxFilterTransport_IDR.Size = new Size(125, 23);
            comboBoxFilterTransport_IDR.SelectedIndexChanged += filterOrSortControl_IDR_Changed;
            toolTipMain_IDR.SetToolTip(comboBoxFilterTransport_IDR, "Фильтрация маршрутов по виду транспорта");

            checkBoxFilterDate_IDR.AutoSize = true;
            checkBoxFilterDate_IDR.Location = new Point(500, 25);
            checkBoxFilterDate_IDR.Name = "checkBoxFilterDate_IDR";
            checkBoxFilterDate_IDR.Text = "Дата введения:";
            checkBoxFilterDate_IDR.CheckedChanged += checkBoxFilterDate_IDR_CheckedChanged;
            toolTipMain_IDR.SetToolTip(checkBoxFilterDate_IDR, "Включить фильтрацию по периоду ввода маршрута");

            dateTimePickerDateFrom_IDR.Enabled = false;
            dateTimePickerDateFrom_IDR.Format = DateTimePickerFormat.Short;
            dateTimePickerDateFrom_IDR.Location = new Point(615, 23);
            dateTimePickerDateFrom_IDR.Name = "dateTimePickerDateFrom_IDR";
            dateTimePickerDateFrom_IDR.Size = new Size(96, 23);
            dateTimePickerDateFrom_IDR.Value = new DateTime(2010, 1, 1);
            dateTimePickerDateFrom_IDR.ValueChanged += filterOrSortControl_IDR_Changed;

            labelDateSeparator_IDR.AutoSize = true;
            labelDateSeparator_IDR.Location = new Point(715, 26);
            labelDateSeparator_IDR.Name = "labelDateSeparator_IDR";
            labelDateSeparator_IDR.Text = "—";

            dateTimePickerDateTo_IDR.Enabled = false;
            dateTimePickerDateTo_IDR.Format = DateTimePickerFormat.Short;
            dateTimePickerDateTo_IDR.Location = new Point(734, 23);
            dateTimePickerDateTo_IDR.Name = "dateTimePickerDateTo_IDR";
            dateTimePickerDateTo_IDR.Size = new Size(96, 23);
            dateTimePickerDateTo_IDR.Value = DateTime.Today;
            dateTimePickerDateTo_IDR.ValueChanged += filterOrSortControl_IDR_Changed;

            checkBoxFilterTime_IDR.AutoSize = true;
            checkBoxFilterTime_IDR.Location = new Point(12, 59);
            checkBoxFilterTime_IDR.Name = "checkBoxFilterTime_IDR";
            checkBoxFilterTime_IDR.Text = "Время (мин):";
            checkBoxFilterTime_IDR.CheckedChanged += checkBoxFilterTime_IDR_CheckedChanged;
            toolTipMain_IDR.SetToolTip(checkBoxFilterTime_IDR, "Включить фильтрацию по времени в пути");

            numericUpDownTimeMin_IDR.Enabled = false;
            numericUpDownTimeMin_IDR.Location = new Point(112, 57);
            numericUpDownTimeMin_IDR.Maximum = 600;
            numericUpDownTimeMin_IDR.Minimum = 1;
            numericUpDownTimeMin_IDR.Name = "numericUpDownTimeMin_IDR";
            numericUpDownTimeMin_IDR.Size = new Size(64, 23);
            numericUpDownTimeMin_IDR.Value = 1;
            numericUpDownTimeMin_IDR.ValueChanged += filterOrSortControl_IDR_Changed;

            labelTimeSeparator_IDR.AutoSize = true;
            labelTimeSeparator_IDR.Location = new Point(180, 60);
            labelTimeSeparator_IDR.Name = "labelTimeSeparator_IDR";
            labelTimeSeparator_IDR.Text = "—";

            numericUpDownTimeMax_IDR.Enabled = false;
            numericUpDownTimeMax_IDR.Location = new Point(198, 57);
            numericUpDownTimeMax_IDR.Maximum = 600;
            numericUpDownTimeMax_IDR.Minimum = 1;
            numericUpDownTimeMax_IDR.Name = "numericUpDownTimeMax_IDR";
            numericUpDownTimeMax_IDR.Size = new Size(64, 23);
            numericUpDownTimeMax_IDR.Value = 120;
            numericUpDownTimeMax_IDR.ValueChanged += filterOrSortControl_IDR_Changed;

            labelSortField_IDR.AutoSize = true;
            labelSortField_IDR.Location = new Point(286, 60);
            labelSortField_IDR.Name = "labelSortField_IDR";
            labelSortField_IDR.Text = "Сортировка:";

            comboBoxSortField_IDR.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortField_IDR.Items.AddRange(new object[]
            {
                "Номер маршрута",
                "Вид транспорта",
                "Дата введения",
                "Начальная остановка",
                "Конечная остановка",
                "Время в пути"
            });
            comboBoxSortField_IDR.Location = new Point(368, 57);
            comboBoxSortField_IDR.Name = "comboBoxSortField_IDR";
            comboBoxSortField_IDR.SelectedIndex = 0;
            comboBoxSortField_IDR.Size = new Size(155, 23);
            comboBoxSortField_IDR.SelectedIndexChanged += filterOrSortControl_IDR_Changed;
            toolTipMain_IDR.SetToolTip(comboBoxSortField_IDR, "Выберите поле для сортировки маршрутов");

            radioButtonSortAsc_IDR.AutoSize = true;
            radioButtonSortAsc_IDR.Checked = true;
            radioButtonSortAsc_IDR.Location = new Point(536, 59);
            radioButtonSortAsc_IDR.Name = "radioButtonSortAsc_IDR";
            radioButtonSortAsc_IDR.Text = "По возрастанию";
            radioButtonSortAsc_IDR.CheckedChanged += filterOrSortControl_IDR_Changed;

            radioButtonSortDesc_IDR.AutoSize = true;
            radioButtonSortDesc_IDR.Location = new Point(664, 59);
            radioButtonSortDesc_IDR.Name = "radioButtonSortDesc_IDR";
            radioButtonSortDesc_IDR.Text = "По убыванию";
            radioButtonSortDesc_IDR.CheckedChanged += filterOrSortControl_IDR_Changed;

            buttonResetFilters_IDR.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonResetFilters_IDR.Location = new Point(1038, 36);
            buttonResetFilters_IDR.Name = "buttonResetFilters_IDR";
            buttonResetFilters_IDR.Size = new Size(110, 32);
            buttonResetFilters_IDR.Text = "Сбросить";
            buttonResetFilters_IDR.UseVisualStyleBackColor = true;
            buttonResetFilters_IDR.Click += buttonResetFilters_IDR_Click;
            toolTipMain_IDR.SetToolTip(buttonResetFilters_IDR, "Очистить поиск, фильтры и вернуть сортировку по умолчанию");

            groupBoxFilterSort_IDR.Controls.Add(buttonResetFilters_IDR);
            groupBoxFilterSort_IDR.Controls.Add(radioButtonSortDesc_IDR);
            groupBoxFilterSort_IDR.Controls.Add(radioButtonSortAsc_IDR);
            groupBoxFilterSort_IDR.Controls.Add(comboBoxSortField_IDR);
            groupBoxFilterSort_IDR.Controls.Add(labelSortField_IDR);
            groupBoxFilterSort_IDR.Controls.Add(numericUpDownTimeMax_IDR);
            groupBoxFilterSort_IDR.Controls.Add(labelTimeSeparator_IDR);
            groupBoxFilterSort_IDR.Controls.Add(numericUpDownTimeMin_IDR);
            groupBoxFilterSort_IDR.Controls.Add(checkBoxFilterTime_IDR);
            groupBoxFilterSort_IDR.Controls.Add(dateTimePickerDateTo_IDR);
            groupBoxFilterSort_IDR.Controls.Add(labelDateSeparator_IDR);
            groupBoxFilterSort_IDR.Controls.Add(dateTimePickerDateFrom_IDR);
            groupBoxFilterSort_IDR.Controls.Add(checkBoxFilterDate_IDR);
            groupBoxFilterSort_IDR.Controls.Add(comboBoxFilterTransport_IDR);
            groupBoxFilterSort_IDR.Controls.Add(labelFilterTransport_IDR);
            groupBoxFilterSort_IDR.Controls.Add(textBoxSearchQuery_IDR);
            groupBoxFilterSort_IDR.Controls.Add(labelSearchQuery_IDR);

            // SplitContainer Content
            splitContainerContent_IDR.Dock = DockStyle.Fill;
            splitContainerContent_IDR.Location = new Point(0, 146);
            splitContainerContent_IDR.Name = "splitContainerContent_IDR";
            splitContainerContent_IDR.Orientation = Orientation.Vertical;
            splitContainerContent_IDR.Size = new Size(1160, 510);
            splitContainerContent_IDR.Panel1MinSize = 360;
            splitContainerContent_IDR.Panel2MinSize = 300;
            splitContainerContent_IDR.SplitterDistance = 720;

            groupBoxRoutesTable_IDR.Controls.Add(dataGridViewRoutes_IDR);
            groupBoxRoutesTable_IDR.Dock = DockStyle.Fill;
            groupBoxRoutesTable_IDR.Name = "groupBoxRoutesTable_IDR";
            groupBoxRoutesTable_IDR.Padding = new Padding(8);
            groupBoxRoutesTable_IDR.Text = "Реестр маршрутов городского транспорта";

            dataGridViewRoutes_IDR.AllowUserToAddRows = false;
            dataGridViewRoutes_IDR.AllowUserToDeleteRows = false;
            dataGridViewRoutes_IDR.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 253);
            dataGridViewRoutes_IDR.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRoutes_IDR.BackgroundColor = SystemColors.Window;
            dataGridViewRoutes_IDR.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRoutes_IDR.Dock = DockStyle.Fill;
            dataGridViewRoutes_IDR.MultiSelect = false;
            dataGridViewRoutes_IDR.Name = "dataGridViewRoutes_IDR";
            dataGridViewRoutes_IDR.ReadOnly = true;
            dataGridViewRoutes_IDR.RowHeadersVisible = false;
            dataGridViewRoutes_IDR.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRoutes_IDR.CellDoubleClick += dataGridViewRoutes_IDR_CellDoubleClick;
            toolTipMain_IDR.SetToolTip(dataGridViewRoutes_IDR, "Двойной щелчок по строке открывает редактирование маршрута");

            splitContainerContent_IDR.Panel1.Controls.Add(groupBoxRoutesTable_IDR);

            // Right analytics panel
            panelRightAnalytics_IDR.Controls.Add(groupBoxChart_IDR);
            panelRightAnalytics_IDR.Controls.Add(groupBoxStatistics_IDR);
            panelRightAnalytics_IDR.Dock = DockStyle.Fill;
            panelRightAnalytics_IDR.Name = "panelRightAnalytics_IDR";

            groupBoxStatistics_IDR.Controls.Add(tableLayoutPanelStats_IDR);
            groupBoxStatistics_IDR.Dock = DockStyle.Top;
            groupBoxStatistics_IDR.Name = "groupBoxStatistics_IDR";
            groupBoxStatistics_IDR.Padding = new Padding(8);
            groupBoxStatistics_IDR.Size = new Size(430, 152);
            groupBoxStatistics_IDR.Text = "Статистика по текущей выборке";

            tableLayoutPanelStats_IDR.ColumnCount = 2;
            tableLayoutPanelStats_IDR.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tableLayoutPanelStats_IDR.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tableLayoutPanelStats_IDR.Dock = DockStyle.Fill;
            tableLayoutPanelStats_IDR.Name = "tableLayoutPanelStats_IDR";
            tableLayoutPanelStats_IDR.RowCount = 5;
            for (int i = 0; i < 5; i++)
            {
                tableLayoutPanelStats_IDR.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            }

            ConfigureStatRow(labelStatCountCaption_IDR, "labelStatCountCaption_IDR", "Количество маршрутов:", labelStatCountValue_IDR, "labelStatCountValue_IDR", 0);
            ConfigureStatRow(labelStatSumCaption_IDR, "labelStatSumCaption_IDR", "Суммарное время в пути (мин):", labelStatSumValue_IDR, "labelStatSumValue_IDR", 1);
            ConfigureStatRow(labelStatAvgCaption_IDR, "labelStatAvgCaption_IDR", "Среднее время в пути (мин):", labelStatAvgValue_IDR, "labelStatAvgValue_IDR", 2);
            ConfigureStatRow(labelStatMinCaption_IDR, "labelStatMinCaption_IDR", "Минимальное время (мин):", labelStatMinValue_IDR, "labelStatMinValue_IDR", 3);
            ConfigureStatRow(labelStatMaxCaption_IDR, "labelStatMaxCaption_IDR", "Максимальное время (мин):", labelStatMaxValue_IDR, "labelStatMaxValue_IDR", 4);

            groupBoxChart_IDR.Controls.Add(pictureBoxChartRoutes_IDR);
            groupBoxChart_IDR.Controls.Add(panelChartControls_IDR);
            groupBoxChart_IDR.Dock = DockStyle.Fill;
            groupBoxChart_IDR.Name = "groupBoxChart_IDR";
            groupBoxChart_IDR.Padding = new Padding(8);
            groupBoxChart_IDR.Text = "Визуализация (гистограмма)";

            panelChartControls_IDR.Controls.Add(comboBoxChartMode_IDR);
            panelChartControls_IDR.Controls.Add(labelChartMode_IDR);
            panelChartControls_IDR.Dock = DockStyle.Top;
            panelChartControls_IDR.Name = "panelChartControls_IDR";
            panelChartControls_IDR.Size = new Size(414, 34);

            labelChartMode_IDR.AutoSize = true;
            labelChartMode_IDR.Location = new Point(3, 8);
            labelChartMode_IDR.Name = "labelChartMode_IDR";
            labelChartMode_IDR.Text = "Показать:";

            comboBoxChartMode_IDR.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxChartMode_IDR.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxChartMode_IDR.Items.AddRange(new object[]
            {
                "Время в пути по маршрутам",
                "Количество по видам транспорта",
                "Среднее время по видам транспорта"
            });
            comboBoxChartMode_IDR.Location = new Point(74, 4);
            comboBoxChartMode_IDR.Name = "comboBoxChartMode_IDR";
            comboBoxChartMode_IDR.SelectedIndex = 0;
            comboBoxChartMode_IDR.Size = new Size(334, 23);
            comboBoxChartMode_IDR.SelectedIndexChanged += comboBoxChartMode_IDR_SelectedIndexChanged;
            toolTipMain_IDR.SetToolTip(comboBoxChartMode_IDR, "Выберите показатель для построения гистограммы");

            pictureBoxChartRoutes_IDR.BackColor = Color.White;
            pictureBoxChartRoutes_IDR.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxChartRoutes_IDR.Dock = DockStyle.Fill;
            pictureBoxChartRoutes_IDR.Name = "pictureBoxChartRoutes_IDR";
            pictureBoxChartRoutes_IDR.Paint += pictureBoxChartRoutes_IDR_Paint;
            pictureBoxChartRoutes_IDR.Resize += pictureBoxChartRoutes_IDR_Resize;

            splitContainerContent_IDR.Panel2.Controls.Add(panelRightAnalytics_IDR);

            // StatusStrip
            statusStripMain_IDR.Items.AddRange(new ToolStripItem[]
            {
                toolStripStatusLabelFile_IDR,
                toolStripStatusLabelCount_IDR
            });
            statusStripMain_IDR.Name = "statusStripMain_IDR";

            toolStripStatusLabelFile_IDR.Name = "toolStripStatusLabelFile_IDR";
            toolStripStatusLabelFile_IDR.Spring = true;
            toolStripStatusLabelFile_IDR.Text = "Файл: не выбран";
            toolStripStatusLabelFile_IDR.TextAlign = ContentAlignment.MiddleLeft;

            toolStripStatusLabelCount_IDR.Name = "toolStripStatusLabelCount_IDR";
            toolStripStatusLabelCount_IDR.Text = "Записей: 0";

            // Dialogs
            openFileDialogCsv_IDR.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogCsv_IDR.Title = "Открыть файл маршрутов CSV";

            saveFileDialogCsv_IDR.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogCsv_IDR.Title = "Сохранить файл маршрутов CSV";
            saveFileDialogCsv_IDR.FileName = "RoutesData.csv";

            // FormMain_IDR
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 680);
            Controls.Add(splitContainerContent_IDR);
            Controls.Add(groupBoxFilterSort_IDR);
            Controls.Add(toolStripMain_IDR);
            Controls.Add(menuStripMain_IDR);
            Controls.Add(statusStripMain_IDR);
            Font = new Font("Segoe UI", 9F);
            MainMenuStrip = menuStripMain_IDR;
            MinimumSize = new Size(960, 600);
            Name = "FormMain_IDR";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Городской транспорт | Спринт #7 | Исламов Д. Р. | СМАРТб-26-1";
            Load += FormMain_IDR_Load;

            menuStripMain_IDR.ResumeLayout(false);
            menuStripMain_IDR.PerformLayout();
            toolStripMain_IDR.ResumeLayout(false);
            toolStripMain_IDR.PerformLayout();
            groupBoxFilterSort_IDR.ResumeLayout(false);
            groupBoxFilterSort_IDR.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTimeMin_IDR).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTimeMax_IDR).EndInit();
            splitContainerContent_IDR.Panel1.ResumeLayout(false);
            splitContainerContent_IDR.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerContent_IDR).EndInit();
            splitContainerContent_IDR.ResumeLayout(false);
            groupBoxRoutesTable_IDR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoutes_IDR).EndInit();
            panelRightAnalytics_IDR.ResumeLayout(false);
            groupBoxStatistics_IDR.ResumeLayout(false);
            tableLayoutPanelStats_IDR.ResumeLayout(false);
            tableLayoutPanelStats_IDR.PerformLayout();
            groupBoxChart_IDR.ResumeLayout(false);
            panelChartControls_IDR.ResumeLayout(false);
            panelChartControls_IDR.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChartRoutes_IDR).EndInit();
            statusStripMain_IDR.ResumeLayout(false);
            statusStripMain_IDR.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void ConfigureStatRow(Label captionLabel, string captionName, string captionText, Label valueLabel, string valueName, int rowIndex)
        {
            captionLabel.Anchor = AnchorStyles.Left;
            captionLabel.AutoSize = true;
            captionLabel.Name = captionName;
            captionLabel.Text = captionText;

            valueLabel.Anchor = AnchorStyles.Right;
            valueLabel.AutoSize = true;
            valueLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            valueLabel.ForeColor = Color.FromArgb(24, 90, 157);
            valueLabel.Name = valueName;
            valueLabel.Text = "0";

            tableLayoutPanelStats_IDR.Controls.Add(captionLabel, 0, rowIndex);
            tableLayoutPanelStats_IDR.Controls.Add(valueLabel, 1, rowIndex);
        }
    }
}
