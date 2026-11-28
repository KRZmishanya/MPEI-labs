#nullable enable
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8
{
    partial class MainForm
    {
        private IContainer? components = null;
        private Label lblTitle = null!;
        private Button btnTask1 = null!;
        private Button btnTask2 = null!;
        private Button btnTask3 = null!;
        private Button btnTask4 = null!;
        private Button btnTask5 = null!;
        private Button btnTask6 = null!;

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
            lblTitle = new Label();
            btnTask1 = new Button();
            btnTask2 = new Button();
            btnTask3 = new Button();
            btnTask4 = new Button();
            btnTask5 = new Button();
            btnTask6 = new Button();
            SuspendLayout();

            lblTitle.AutoSize = false;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 18);
            lblTitle.Size = new Size(440, 32);
            lblTitle.Text = "Лабораторная работа №8 — Вариант 8 (Ильин)";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            ConfigureMenuButton(btnTask1, "1. Линейные программы: Z(A)", 65, 1, btnTask1_Click);
            ConfigureMenuButton(btnTask2, "2. Циклические программы: Сумма цифр числа", 115, 2, btnTask2_Click);
            ConfigureMenuButton(btnTask3, "3. Одномерные массивы (вар. 8): Вставки + min > 0", 165, 3, btnTask3_Click);
            ConfigureMenuButton(btnTask4, "4. Двумерные массивы (вар. 8): Обмен 1-го и посл. в строках", 215, 4, btnTask4_Click);
            ConfigureMenuButton(btnTask5, "5. Строки (вар. 8): Слова длиной <= 4 букв", 265, 5, btnTask5_Click);
            ConfigureMenuButton(btnTask6, "6. Регулярные выражения (вар. 8): Время ЧЧ.ММ.СС", 315, 6, btnTask6_Click);

            ClientSize = new Size(480, 380);
            Controls.Add(lblTitle);
            Controls.Add(btnTask1);
            Controls.Add(btnTask2);
            Controls.Add(btnTask3);
            Controls.Add(btnTask4);
            Controls.Add(btnTask5);
            Controls.Add(btnTask6);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ЛР 8 — Вариант 8";
            ResumeLayout(false);
        }

        private void ConfigureMenuButton(Button btn, string text, int top, int tabIndex, EventHandler handler)
        {
            btn.Location = new Point(24, top);
            btn.Size = new Size(432, 38);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.UseVisualStyleBackColor = true;
            btn.Click += handler;
        }
    }
}
