namespace Tyuiu.IslamovDR.Sprint7.Project.V14
{
    partial class FormAbout_IDR
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeaderAbout_IDR = null!;
        private Label labelTitleAbout_IDR = null!;
        private Label labelSubtitleAbout_IDR = null!;
        private TextBox textBoxInfoAbout_IDR = null!;
        private Button buttonCloseAbout_IDR = null!;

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
            panelHeaderAbout_IDR = new Panel();
            labelTitleAbout_IDR = new Label();
            labelSubtitleAbout_IDR = new Label();
            textBoxInfoAbout_IDR = new TextBox();
            buttonCloseAbout_IDR = new Button();

            panelHeaderAbout_IDR.SuspendLayout();
            SuspendLayout();

            panelHeaderAbout_IDR.BackColor = Color.FromArgb(24, 90, 157);
            panelHeaderAbout_IDR.Controls.Add(labelSubtitleAbout_IDR);
            panelHeaderAbout_IDR.Controls.Add(labelTitleAbout_IDR);
            panelHeaderAbout_IDR.Dock = DockStyle.Top;
            panelHeaderAbout_IDR.Name = "panelHeaderAbout_IDR";
            panelHeaderAbout_IDR.Size = new Size(460, 74);

            labelTitleAbout_IDR.AutoSize = true;
            labelTitleAbout_IDR.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            labelTitleAbout_IDR.ForeColor = Color.White;
            labelTitleAbout_IDR.Location = new Point(16, 12);
            labelTitleAbout_IDR.Name = "labelTitleAbout_IDR";
            labelTitleAbout_IDR.Text = "Городской транспорт";

            labelSubtitleAbout_IDR.AutoSize = true;
            labelSubtitleAbout_IDR.Font = new Font("Segoe UI", 9F);
            labelSubtitleAbout_IDR.ForeColor = Color.FromArgb(220, 235, 250);
            labelSubtitleAbout_IDR.Location = new Point(18, 42);
            labelSubtitleAbout_IDR.Name = "labelSubtitleAbout_IDR";
            labelSubtitleAbout_IDR.Text = "Учебный проект — Спринт #7 | Вариант #14";

            textBoxInfoAbout_IDR.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxInfoAbout_IDR.BackColor = SystemColors.Window;
            textBoxInfoAbout_IDR.BorderStyle = BorderStyle.FixedSingle;
            textBoxInfoAbout_IDR.Font = new Font("Segoe UI", 9F);
            textBoxInfoAbout_IDR.Location = new Point(16, 90);
            textBoxInfoAbout_IDR.Multiline = true;
            textBoxInfoAbout_IDR.Name = "textBoxInfoAbout_IDR";
            textBoxInfoAbout_IDR.ReadOnly = true;
            textBoxInfoAbout_IDR.Size = new Size(428, 175);
            textBoxInfoAbout_IDR.TabStop = false;
            textBoxInfoAbout_IDR.Text =
                "Приложение: Информационная система «Городской транспорт»\r\n" +
                "Версия: 1.0 (.NET 8 Windows Forms)\r\n" +
                "Дисциплина: Программирование C# (ТИУ)\r\n" +
                "Спринт #7 — Разработка учебного проекта (Project.V14)\r\n\r\n" +
                "Выполнил: Исламов Даниил Радикович\r\n" +
                "Группа: СМАРТб-26-1\r\n\r\n" +
                "Назначение: учёт, поиск, фильтрация, сортировка, статистический анализ и визуализация маршрутов городского транспорта с хранением данных в CSV.";

            buttonCloseAbout_IDR.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCloseAbout_IDR.DialogResult = DialogResult.OK;
            buttonCloseAbout_IDR.Location = new Point(344, 278);
            buttonCloseAbout_IDR.Name = "buttonCloseAbout_IDR";
            buttonCloseAbout_IDR.Size = new Size(100, 30);
            buttonCloseAbout_IDR.Text = "Закрыть";
            buttonCloseAbout_IDR.UseVisualStyleBackColor = true;
            buttonCloseAbout_IDR.Click += buttonCloseAbout_IDR_Click;

            AcceptButton = buttonCloseAbout_IDR;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 322);
            Controls.Add(buttonCloseAbout_IDR);
            Controls.Add(textBoxInfoAbout_IDR);
            Controls.Add(panelHeaderAbout_IDR);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout_IDR";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе — Городской транспорт";

            panelHeaderAbout_IDR.ResumeLayout(false);
            panelHeaderAbout_IDR.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
