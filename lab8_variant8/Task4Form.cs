using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8
{
    public partial class Task4Form : Form
    {
        private int _m;
        private int _n;

        public Task4Form()
        {
            InitializeComponent();
        }

        private void DimensionKeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private static void ConfigureGrid(DataGridView dgv, int rows, int cols, bool readOnly)
        {
            dgv.Columns.Clear();
            dgv.Rows.Clear();

            for (int j = 0; j < cols; j++)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = "Col" + j,
                    HeaderText = $"[{j}]",
                    Width = 55
                };
                dgv.Columns.Add(col);
            }

            for (int i = 0; i < rows; i++)
            {
                dgv.Rows.Add();
                dgv.Rows[i].HeaderCell.Value = i.ToString();
            }

            dgv.ReadOnly = readOnly;
        }

        private void btnCreate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBoxM.Text.Trim(), out int m) || m <= 0 || m > 30 ||
                !int.TryParse(textBoxN.Text.Trim(), out int n) || n <= 0 || n > 30)
            {
                MessageBox.Show("Введите целые размеры m и n от 1 до 30.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _m = m;
            _n = n;
            lblError.Text = string.Empty;

            ConfigureGrid(dataGridViewInput, _m, _n, readOnly: false);
            ConfigureGrid(dataGridViewResult, _m, _n, readOnly: true);
        }

        private void btnRandom_Click(object? sender, EventArgs e)
        {
            if (_m <= 0 || _n <= 0 || dataGridViewInput.RowCount != _m || dataGridViewInput.ColumnCount != _n)
            {
                btnCreate_Click(sender, e);
                if (_m <= 0 || _n <= 0)
                {
                    return;
                }
            }

            lblError.Text = string.Empty;
            for (int i = 0; i < _m; i++)
            {
                for (int j = 0; j < _n; j++)
                {
                    dataGridViewInput.Rows[i].Cells[j].Value = Random.Shared.Next(-50, 51);
                    dataGridViewResult.Rows[i].Cells[j].Value = null;
                }
            }
        }

        private void btnProcess_Click(object? sender, EventArgs e)
        {
            if (_m <= 0 || _n <= 0 || dataGridViewInput.RowCount != _m || dataGridViewInput.ColumnCount != _n)
            {
                MessageBox.Show("Сначала создайте матрицу.", "Нет матрицы",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int[,] matrix = new int[_m, _n];
            for (int i = 0; i < _m; i++)
            {
                for (int j = 0; j < _n; j++)
                {
                    object? rawObj = dataGridViewInput.Rows[i].Cells[j].Value;
                    string raw = rawObj?.ToString()?.Trim() ?? string.Empty;

                    if (!int.TryParse(raw, out int val))
                    {
                        lblError.ForeColor = Color.DarkRed;
                        lblError.Text = $"Значение элемента A[{i}, {j}] некорректно. Повторите ввод (требуется целое число).";
                        dataGridViewInput.ClearSelection();
                        dataGridViewInput.Rows[i].Cells[j].Selected = true;
                        dataGridViewInput.CurrentCell = dataGridViewInput.Rows[i].Cells[j];
                        return;
                    }

                    matrix[i, j] = val;
                }
            }

            lblError.ForeColor = Color.DarkGreen;
            lblError.Text = "Проверка пройдена. Первый и последний элементы каждой строки переставлены.";

            int[,] swapped = Lab8Logic.SwapFirstAndLastInRows(matrix);
            for (int i = 0; i < _m; i++)
            {
                for (int j = 0; j < _n; j++)
                {
                    dataGridViewResult.Rows[i].Cells[j].Value = swapped[i, j];
                }
            }
        }
    }
}
