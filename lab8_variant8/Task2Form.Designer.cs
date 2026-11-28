#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8
{
    partial class Task2Form
    {
        private IContainer? components = null;
        private Label lblTitle = null!;
        private Label label1 = null!;
        private Label label2 = null!;
        private TextBox textBox1 = null!;
        private TextBox textBox2 = null!;
        private Button button1 = null!;
        private Button button2 = null!;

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
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();

            lblTitle.Location = new Point(20, 18);
            lblTitle.Size = new Size(380, 26);
            lblTitle.Text = "Сумма цифр натурального числа (только цифры 0–9)";
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            label1.Location = new Point(20, 62);
            label1.Size = new Size(155, 24);
            label1.Text = "Натуральное число:";

            textBox1.Location = new Point(185, 59);
            textBox1.Size = new Size(205, 27);
            textBox1.TabIndex = 1;
            textBox1.KeyPress += textBox1_KeyPress;
            textBox1.TextChanged += textBox1_TextChanged;

            label2.Location = new Point(20, 102);
            label2.Size = new Size(155, 24);
            label2.Text = "Сумма цифр:";

            textBox2.Location = new Point(185, 99);
            textBox2.Size = new Size(205, 27);
            textBox2.ReadOnly = true;
            textBox2.TabIndex = 2;

            button1.Location = new Point(150, 145);
            button1.Size = new Size(115, 34);
            button1.Text = "Вычислить";
            button1.TabIndex = 3;
            button1.Click += button1_Click;

            button2.Location = new Point(275, 145);
            button2.Size = new Size(115, 34);
            button2.Text = "Очистить";
            button2.TabIndex = 4;
            button2.Click += button2_Click;

            ClientSize = new Size(415, 200);
            Controls.Add(lblTitle);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(button1);
            Controls.Add(button2);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Задание 2: Циклическая программа";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
