#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8
{
    partial class Task5Form
    {
        private IContainer? components = null;
        private Label labelInput = null!;
        private Label labelCount = null!;
        private Label labelWords = null!;
        private TextBox textBoxInput = null!;
        private TextBox textBoxCount = null!;
        private TextBox textBoxWords = null!;
        private Button btnCount = null!;
        private Button btnExample = null!;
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
            labelInput = new Label();
            labelCount = new Label();
            labelWords = new Label();
            textBoxInput = new TextBox();
            textBoxCount = new TextBox();
            textBoxWords = new TextBox();
            btnCount = new Button();
            btnExample = new Button();
            btnClear = new Button();
            SuspendLayout();

            labelInput.Location = new Point(20, 18);
            labelInput.Size = new Size(560, 24);
            labelInput.Text = "Введите текст (несколько предложений):";

            textBoxInput.Location = new Point(20, 45);
            textBoxInput.Size = new Size(560, 130);
            textBoxInput.Multiline = true;
            textBoxInput.ScrollBars = ScrollBars.Vertical;
            textBoxInput.AcceptsReturn = true;
            textBoxInput.TabIndex = 1;

            btnCount.Location = new Point(20, 188);
            btnCount.Size = new Size(170, 34);
            btnCount.Text = "Подсчитать слова";
            btnCount.TabIndex = 2;
            btnCount.Click += btnCount_Click;

            btnExample.Location = new Point(205, 188);
            btnExample.Size = new Size(155, 34);
            btnExample.Text = "Пример текста";
            btnExample.TabIndex = 3;
            btnExample.Click += btnExample_Click;

            btnClear.Location = new Point(375, 188);
            btnClear.Size = new Size(115, 34);
            btnClear.Text = "Очистить";
            btnClear.TabIndex = 4;
            btnClear.Click += btnClear_Click;

            labelCount.Location = new Point(20, 238);
            labelCount.Size = new Size(330, 24);
            labelCount.Text = "Количество слов длиной не более 4 букв:";

            textBoxCount.Location = new Point(360, 235);
            textBoxCount.Size = new Size(220, 27);
            textBoxCount.ReadOnly = true;
            textBoxCount.TabIndex = 5;

            labelWords.Location = new Point(20, 274);
            labelWords.Size = new Size(350, 24);
            labelWords.Text = "Найденные слова (<= 4 букв):";

            textBoxWords.Location = new Point(20, 300);
            textBoxWords.Size = new Size(560, 120);
            textBoxWords.Multiline = true;
            textBoxWords.ScrollBars = ScrollBars.Vertical;
            textBoxWords.ReadOnly = true;
            textBoxWords.TabIndex = 6;

            ClientSize = new Size(600, 440);
            Controls.Add(labelInput);
            Controls.Add(textBoxInput);
            Controls.Add(btnCount);
            Controls.Add(btnExample);
            Controls.Add(btnClear);
            Controls.Add(labelCount);
            Controls.Add(textBoxCount);
            Controls.Add(labelWords);
            Controls.Add(textBoxWords);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Задание 5 (вар. 8): Строки — слова <= 4 букв";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
