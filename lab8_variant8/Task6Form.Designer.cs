#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8
{
    partial class Task6Form
    {
        private IContainer? components = null;
        private Label labelFile = null!;
        private Label labelValid = null!;
        private Label labelInvalid = null!;
        private Label labelOutput = null!;
        private TextBox textBoxFile = null!;
        private TextBox textBoxValid = null!;
        private TextBox textBoxInvalid = null!;
        private TextBox textBoxOutput = null!;
        private Button btnOpen = null!;
        private Button btnSample = null!;
        private OpenFileDialog openFileDialog1 = null!;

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
            labelFile = new Label();
            labelValid = new Label();
            labelInvalid = new Label();
            labelOutput = new Label();
            textBoxFile = new TextBox();
            textBoxValid = new TextBox();
            textBoxInvalid = new TextBox();
            textBoxOutput = new TextBox();
            btnOpen = new Button();
            btnSample = new Button();
            openFileDialog1 = new OpenFileDialog();
            SuspendLayout();

            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog1.Title = "Выберите текстовый файл";

            btnOpen.Location = new Point(20, 16);
            btnOpen.Size = new Size(195, 34);
            btnOpen.Text = "Выбрать текстовый файл";
            btnOpen.TabIndex = 1;
            btnOpen.Click += btnOpen_Click;

            btnSample.Location = new Point(225, 16);
            btnSample.Size = new Size(215, 34);
            btnSample.Text = "Проверить sample_times.txt";
            btnSample.TabIndex = 2;
            btnSample.Click += btnSample_Click;

            labelFile.Location = new Point(20, 62);
            labelFile.Size = new Size(70, 24);
            labelFile.Text = "Файл:";

            textBoxFile.Location = new Point(95, 59);
            textBoxFile.Size = new Size(515, 27);
            textBoxFile.ReadOnly = true;
            textBoxFile.TabIndex = 3;

            labelValid.Location = new Point(20, 100);
            labelValid.Size = new Size(175, 24);
            labelValid.Text = "Корректных времен:";

            textBoxValid.Location = new Point(200, 97);
            textBoxValid.Size = new Size(90, 27);
            textBoxValid.ReadOnly = true;
            textBoxValid.TabIndex = 4;

            labelInvalid.Location = new Point(315, 100);
            labelInvalid.Size = new Size(185, 24);
            labelInvalid.Text = "Некорректных времен:";

            textBoxInvalid.Location = new Point(510, 97);
            textBoxInvalid.Size = new Size(100, 27);
            textBoxInvalid.ReadOnly = true;
            textBoxInvalid.TabIndex = 5;

            labelOutput.Location = new Point(20, 138);
            labelOutput.Size = new Size(400, 24);
            labelOutput.Text = "Найденное время (формат ЧЧ.ММ.СС) и результат проверки:";

            textBoxOutput.Location = new Point(20, 166);
            textBoxOutput.Size = new Size(590, 225);
            textBoxOutput.Multiline = true;
            textBoxOutput.ScrollBars = ScrollBars.Vertical;
            textBoxOutput.ReadOnly = true;
            textBoxOutput.TabIndex = 6;

            ClientSize = new Size(630, 410);
            Controls.Add(btnOpen);
            Controls.Add(btnSample);
            Controls.Add(labelFile);
            Controls.Add(textBoxFile);
            Controls.Add(labelValid);
            Controls.Add(textBoxValid);
            Controls.Add(labelInvalid);
            Controls.Add(textBoxInvalid);
            Controls.Add(labelOutput);
            Controls.Add(textBoxOutput);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Задание 6 (вар. 8): Регулярные выражения — время ЧЧ.ММ.СС";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
