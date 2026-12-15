namespace Tyuiu.IslamovDR.Sprint7.Project.V14
{
    partial class FormManual_IDR
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox textBoxManualContent_IDR = null!;
        private Button buttonCloseManual_IDR = null!;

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
            textBoxManualContent_IDR = new TextBox();
            buttonCloseManual_IDR = new Button();
            SuspendLayout();

            textBoxManualContent_IDR.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxManualContent_IDR.BackColor = SystemColors.Window;
            textBoxManualContent_IDR.Font = new Font("Segoe UI", 9F);
            textBoxManualContent_IDR.Location = new Point(14, 14);
            textBoxManualContent_IDR.Multiline = true;
            textBoxManualContent_IDR.Name = "textBoxManualContent_IDR";
            textBoxManualContent_IDR.ReadOnly = true;
            textBoxManualContent_IDR.ScrollBars = ScrollBars.Vertical;
            textBoxManualContent_IDR.Size = new Size(572, 340);
            textBoxManualContent_IDR.TabStop = false;
            textBoxManualContent_IDR.Text =
                "КРАТКОЕ РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ\r\n" +
                "Информационная система «Городской транспорт»\r\n\r\n" +
                "1. РАБОТА С ФАЙЛАМИ CSV\r\n" +
                "• При запуске автоматически загружается базовый файл Data\\RoutesData.csv.\r\n" +
                "• Через меню «Файл → Открыть CSV...» или кнопку «Открыть» на панели инструментов можно загрузить любой CSV-файл с разделителем «;».\r\n" +
                "• Для сохранения изменений используйте «Файл → Сохранить» или «Сохранить как...».\r\n\r\n" +
                "2. ДОБАВЛЕНИЕ, РЕДАКТИРОВАНИЕ И УДАЛЕНИЕ\r\n" +
                "• Нажмите «Добавить» для создания нового маршрута (вид транспорта, номер, дата введения, начальная и конечная остановки, время в пути, примечание).\r\n" +
                "• Выберите строку в таблице и нажмите «Изменить» (либо дважды щёлкните по строке) для редактирования.\r\n" +
                "• Выберите строку и нажмите «Удалить» для удаления маршрута с подтверждением.\r\n\r\n" +
                "3. ПОИСК, ФИЛЬТРАЦИЯ И СОРТИРОВКА\r\n" +
                "• Введите текст в поле «Поиск» — фильтрация по всем полям выполняется мгновенно.\r\n" +
                "• Выберите вид транспорта в выпадающем списке для отбора по типу ТС.\r\n" +
                "• Отметьте флажок «Дата введения» и задайте период «с» / «по» для отбора по дате.\r\n" +
                "• Отметьте «Время (мин)» для фильтрации маршрутов по длительности поездки.\r\n" +
                "• Выберите поле сортировки и направление (По возрастанию / По убыванию).\r\n" +
                "• Кнопка «Сбросить» возвращает исходное отображение всех записей.\r\n\r\n" +
                "4. СТАТИСТИКА И ГРАФИКИ\r\n" +
                "• В правой части окна автоматически пересчитываются показатели по текущей выборке: количество маршрутов, сумма, среднее, минимум и максимум времени в пути.\r\n" +
                "• Ниже отображается наглядная гистограмма. В списке над графиком можно переключать режим отображения (по маршрутам, по видам транспорта, среднее время).";

            buttonCloseManual_IDR.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCloseManual_IDR.DialogResult = DialogResult.OK;
            buttonCloseManual_IDR.Location = new Point(486, 366);
            buttonCloseManual_IDR.Name = "buttonCloseManual_IDR";
            buttonCloseManual_IDR.Size = new Size(100, 30);
            buttonCloseManual_IDR.Text = "Понятно";
            buttonCloseManual_IDR.UseVisualStyleBackColor = true;
            buttonCloseManual_IDR.Click += buttonCloseManual_IDR_Click;

            AcceptButton = buttonCloseManual_IDR;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 410);
            Controls.Add(buttonCloseManual_IDR);
            Controls.Add(textBoxManualContent_IDR);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(460, 340);
            Name = "FormManual_IDR";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Руководство пользователя — Городской транспорт";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
