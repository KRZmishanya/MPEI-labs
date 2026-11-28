#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8
{
    partial class Task4Form
    {
        private IContainer? components = null;
        private Label labelM = null!;
        private Label labelN = null!;
        private Label labelInput = null!;
        private Label labelResult = null!;
        private Label lblError = null!;
        private TextBox textBoxM = null!;
        private TextBox textBoxN = null!;
        private Button btnCreate = null!;
        private Button btnRandom = null!;
        private Button btnProcess = null!;
        private DataGridView dataGridViewInput = null!;
        private DataGridView dataGridViewResult = null!;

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
            labelM = new Label();
            labelN = new Label();
            labelInput = new Label();
            labelResult = new Label();
            lblError = new Label();
            textBoxM = new TextBox();
            textBoxN = new TextBox();
            btnCreate = new Button();
            btnRandom = new Button();
            btnProcess = new Button();
            dataGridViewInput = new DataGridView();
            dataGridViewResult = new DataGridView();
            ((ISupportInitialize)dataGridViewInput).BeginInit();
            ((ISupportInitialize)dataGridViewResult).BeginInit();
            SuspendLayout();

            labelM.Location = new Point(20, 20);
            labelM.Size = new Size(85, 24);
            labelM.Text = "Строк (m):";

            textBoxM.Location = new Point(108, 17);
            textBoxM.Size = new Size(60, 27);
            textBoxM.Text = "3";
            textBoxM.TabIndex = 1;
            textBoxM.KeyPress += DimensionKeyPress;

            labelN.Location = new Point(185, 20);
            labelN.Size = new Size(105, 24);
            labelN.Text = "Столбцов (n):";

            textBoxN.Location = new Point(295, 17);
            textBoxN.Size = new Size(60, 27);
            textBoxN.Text = "4";
            textBoxN.TabIndex = 2;
            textBoxN.KeyPress += DimensionKeyPress;

            btnCreate.Location = new Point(375, 15);
            btnCreate.Size = new Size(140, 32);
            btnCreate.Text = "Создать матрицы";
            btnCreate.TabIndex = 3;
            btnCreate.Click += btnCreate_Click;

            btnRandom.Location = new Point(525, 15);
            btnRandom.Size = new Size(160, 32);
            btnRandom.Text = "Заполнить случайно";
            btnRandom.TabIndex = 4;
            btnRandom.Click += btnRandom_Click;

            btnProcess.Location = new Point(695, 15);
            btnProcess.Size = new Size(185, 32);
            btnProcess.Text = "Проверить и поменять";
            btnProcess.TabIndex = 5;
            btnProcess.Click += btnProcess_Click;

            labelInput.Location = new Point(20, 62);
            labelInput.Size = new Size(420, 24);
            labelInput.Text = "Исходная матрица A (целые числа):";

            labelResult.Location = new Point(455, 62);
            labelResult.Size = new Size(425, 24);
            labelResult.Text = "Результат (обмен 1-го и последнего элементов строк):";

            dataGridViewInput.Location = new Point(20, 90);
            dataGridViewInput.Size = new Size(420, 275);
            dataGridViewInput.AllowUserToAddRows = false;
            dataGridViewInput.AllowUserToDeleteRows = false;
            dataGridViewInput.RowHeadersWidth = 50;
            dataGridViewInput.TabIndex = 6;

            dataGridViewResult.Location = new Point(455, 90);
            dataGridViewResult.Size = new Size(425, 275);
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AllowUserToDeleteRows = false;
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersWidth = 50;
            dataGridViewResult.TabIndex = 7;

            lblError.Location = new Point(20, 378);
            lblError.Size = new Size(860, 26);
            lblError.Text = string.Empty;

            ClientSize = new Size(900, 420);
            Controls.Add(labelM);
            Controls.Add(textBoxM);
            Controls.Add(labelN);
            Controls.Add(textBoxN);
            Controls.Add(btnCreate);
            Controls.Add(btnRandom);
            Controls.Add(btnProcess);
            Controls.Add(labelInput);
            Controls.Add(labelResult);
            Controls.Add(dataGridViewInput);
            Controls.Add(dataGridViewResult);
            Controls.Add(lblError);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Задание 4 (вар. 8): Прямоугольная матрица";
            ((ISupportInitialize)dataGridViewInput).EndInit();
            ((ISupportInitialize)dataGridViewResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
