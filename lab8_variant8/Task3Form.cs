using System;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Lab8
{
    public partial class Task3Form : Form
    {
        private double[]? _sourceArray;

        public Task3Form()
        {
            InitializeComponent();
        }

        private void textBox1_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private static string FormatArray(double[] arr)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < arr.Length; i++)
            {
                sb.AppendFormat(CultureInfo.InvariantCulture, "[{0}] = {1:0.00}", i, arr[i]);
                if (i + 1 < arr.Length)
                {
                    sb.AppendLine();
                }
            }
            return sb.ToString();
        }

        private void btnFill_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text.Trim(), out int n) || n <= 0 || n > 10000)
            {
                MessageBox.Show("Введите корректное целое n от 1 до 10000.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            _sourceArray = Lab8Logic.GenerateRandomDoubles(n);
            textBox2.Text = FormatArray(_sourceArray);
            textBox3.Clear();
            textBox4.Clear();
        }

        private void btnSolve_Click(object? sender, EventArgs e)
        {
            if (_sourceArray == null || _sourceArray.Length == 0)
            {
                MessageBox.Show("Сначала заполните массив.", "Нет данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double[] sorted = Lab8Logic.InsertionSort(_sourceArray);
            textBox3.Text = FormatArray(sorted);

            double? minPos = Lab8Logic.FindMinPositive(_sourceArray);
            textBox4.Text = minPos.HasValue
                ? minPos.Value.ToString("0.00", CultureInfo.InvariantCulture)
                : "Положительных элементов нет";
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            _sourceArray = null;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox1.Focus();
        }
    }
}
