#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8
{
    partial class Task3Form
    {
        private IContainer? components = null;
        private Label label1 = null!;
        private Label label2 = null!;
        private Label label3 = null!;
        private Label label4 = null!;
        private TextBox textBox1 = null!;
        private TextBox textBox2 = null!;
        private TextBox textBox3 = null!;
        private TextBox textBox4 = null!;
        private Button btnFill = null!;
        private Button btnSolve = null!;
        private Button btnClear = null!;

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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            btnFill = new Button();
            btnSolve = new Button();
            btnClear = new Button();
            SuspendLayout();

            label1.Location = new Point(20, 20);
            label1.Size = new Size(190, 24);
            label1.Text = "Количество элементов (n):";

            textBox1.Location = new Point(215, 17);
            textBox1.Size = new Size(100, 27);
            textBox1.TabIndex = 1;
            textBox1.KeyPress += textBox1_KeyPress;

            btnFill.Location = new Point(330, 15);
            btnFill.Size = new Size(115, 32);
            btnFill.Text = "Заполнить";
            btnFill.TabIndex = 2;
            btnFill.Click += btnFill_Click;

            btnSolve.Location = new Point(455, 15);
            btnSolve.Size = new Size(155, 32);
            btnSolve.Text = "Сортировка и мин > 0";
            btnSolve.TabIndex = 3;
            btnSolve.Click += btnSolve_Click;

            btnClear.Location = new Point(620, 15);
            btnClear.Size = new Size(95, 32);
            btnClear.Text = "Очистить";
            btnClear.TabIndex = 4;
            btnClear.Click += btnClear_Click;

            label2.Location = new Point(20, 62);
            label2.Size = new Size(330, 24);
            label2.Text = "Исходный массив (double[]):";

            label3.Location = new Point(375, 62);
            label3.Size = new Size(340, 24);
            label3.Text = "После сортировки вставками:";

            textBox2.Location = new Point(20, 90);
            textBox2.Size = new Size(335, 250);
            textBox2.Multiline = true;
            textBox2.ScrollBars = ScrollBars.Vertical;
            textBox2.ReadOnly = true;
            textBox2.TabIndex = 5;

            textBox3.Location = new Point(375, 90);
            textBox3.Size = new Size(340, 250);
            textBox3.Multiline = true;
            textBox3.ScrollBars = ScrollBars.Vertical;
            textBox3.ReadOnly = true;
            textBox3.TabIndex = 6;

            label4.Location = new Point(20, 358);
            label4.Size = new Size(275, 24);
            label4.Text = "Минимальный среди положительных:";

            textBox4.Location = new Point(305, 355);
            textBox4.Size = new Size(410, 27);
            textBox4.ReadOnly = true;
            textBox4.TabIndex = 7;

            ClientSize = new Size(735, 405);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(btnFill);
            Controls.Add(btnSolve);
            Controls.Add(btnClear);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(textBox4);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Задание 3 (вар. 8): Вещественный массив, вставки, min > 0";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
